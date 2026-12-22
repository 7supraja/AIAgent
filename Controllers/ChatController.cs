using Microsoft.AspNetCore.Mvc;
using AIAgent.Models;
using AIAgent.Services;

namespace AIAgent.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {

        private readonly ClaudeService _claudeService;

        public ChatController(ClaudeService claudeService)
        {
            _claudeService = claudeService;
        }

        [HttpGet]
        public ActionResult Get()
        {
            return Ok("AI Agent API is working!");
        }

        [HttpPost]
        public async Task<IActionResult> Chat([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Message cannot be empty.");
            }

            try
            {
                string response = await _claudeService.GetResponseAsync(request.Message);
                return Ok(new { message = response });
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "Unable to get a response from AI passport Gateway.");
            }
        }

    }
}