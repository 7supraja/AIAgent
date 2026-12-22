using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace AIAgent.Services
{
    public class ClaudeService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apikey;

        public ClaudeService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apikey = configuration["AIPassport:ApiKey"]?.Trim() ?? throw new InvalidOperationException("AI Passport API key is missing.");
        }

        public async Task<string> GetResponseAsync(string message)
        {
            var requestBody = new
            {
                model = "anthropic.claude-haiku-5-5",
                messages = new[]
                {
                    new { role = "user", content = message }
                },
                max_tokens = 300
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, "https://openai.generative-eu.engine.capgemini.com/v1/chat/completions");

            request.Headers.UserAgent.ParseAdd("HRPolicyAgent/1.0");
            request.Headers.Accept.ParseAdd("application/json");

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apikey);
            request.Content = JsonContent.Create(requestBody);

            using var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                string errorBody = await response.Content.ReadAsStringAsync();

                Console.WriteLine("Gateway error: " + errorBody);

                Console.WriteLine($"Status Code: {(int)response.StatusCode}");
                Console.WriteLine($"Content Type: {response.Content.Headers.ContentType}");

                // Inspect errorBody locally. Do not print secrets.
                throw new HttpRequestException(
                    $"AI Passport returned HTTP {(int)response.StatusCode}");
            }

            using var result = await response.Content.ReadFromJsonAsync<JsonDocument>();

            return result?.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "No response generated.";     
        }
    }
}