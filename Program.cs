using AIAgent.Services;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Add controller services
builder.Services.AddControllers();
builder.Services.AddHttpClient<ClaudeService>();

// Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

var frontendpPath = Path.Combine(Directory.GetCurrentDirectory(), "frontend");

var frontendFiles = new PhysicalFileProvider(frontendpPath);

app.UseDefaultFiles(new DefaultFilesOptions
{
    FileProvider = frontendFiles
});

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = frontendFiles,
    RequestPath = ""
});

// Enable Swagger in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();