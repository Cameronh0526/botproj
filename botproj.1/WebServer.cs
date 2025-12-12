using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace ScreenReaderBot;

public class WebServer
{
    private readonly IConfiguration _configuration;
    private readonly OcrService _ocrService;
    private WebApplication? _app;

    public WebServer(IConfiguration configuration)
    {
        _configuration = configuration;
        _ocrService = new OcrService();
    }
    
    private string? GetApiKey()
    {
        // Try multiple sources to ensure we always get the key
        var apiKey = _configuration["ApiSettings:ApiKey"];
        
        // Also try environment variable as fallback
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "your-api-key-here")
        {
            apiKey = Environment.GetEnvironmentVariable("API_KEY") 
                  ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY")
                  ?? Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY");
        }
        
        return string.IsNullOrWhiteSpace(apiKey) || apiKey == "your-api-key-here" ? null : apiKey;
    }
    
    private bool HasValidApiKey()
    {
        var apiKey = GetApiKey();
        return !string.IsNullOrWhiteSpace(apiKey) && apiKey != "your-api-key-here";
    }
    
    private AiChatbotService CreateChatbotService()
    {
        var apiKey = GetApiKey();
        var provider = _configuration["ApiSettings:Provider"] ?? "openai";
        var model = _configuration["ApiSettings:Model"];
        model = (model == "auto" || string.IsNullOrWhiteSpace(model)) ? null : model;
        
        return new AiChatbotService(apiKey, provider, model);
    }

    public async Task StartAsync(string url = "http://localhost:5000")
    {
        var builder = WebApplication.CreateBuilder();
        
        // Add CORS to allow browser extension
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        _app = builder.Build();
        _app.UseCors();

        // Health check endpoint
        _app.MapGet("/api/health", () => Results.Ok(new { status = "healthy", message = "AI Screen Reader is running" }));

        // Analyze text endpoint
        _app.MapPost("/api/analyze", async (HttpContext context) =>
        {
            try
            {
                var body = await new StreamReader(context.Request.Body).ReadToEndAsync();
                dynamic? requestData = JsonConvert.DeserializeObject(body);
                
                if (requestData == null)
                {
                    return Results.BadRequest(new { error = "Invalid request body" });
                }

                string text = requestData.text?.ToString() ?? "";
                string? question = requestData.question?.ToString();

                if (string.IsNullOrWhiteSpace(text))
                {
                    return Results.BadRequest(new { error = "No text provided" });
                }

                // Always check API key fresh on each request
                var hasApiKey = HasValidApiKey();
                
                if (!hasApiKey)
                {
                    Console.WriteLine("⚠️  WARNING: No API key found on request. Checking configuration...");
                    var apiKey = GetApiKey();
                    Console.WriteLine($"   API Key status: {(string.IsNullOrWhiteSpace(apiKey) ? "NULL/EMPTY" : "FOUND")}");
                }

                string aiResponse;
                if (hasApiKey)
                {
                    // Create chatbot service fresh on each request to ensure API key is current
                    var chatbot = CreateChatbotService();
                    aiResponse = await chatbot.GetResponseAsync(text, question);
                }
                else
                {
                    aiResponse = "[DEMO MODE - No API key configured]\n\n" +
                                "This is the text captured from your browser.\n\n" +
                                $"Text length: {text.Length} characters\n" +
                                $"Word count: {text.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length} words\n\n" +
                                "To get AI-powered analysis, configure your API key:\n" +
                                "dotnet user-secrets set \"ApiSettings:ApiKey\" \"your-key\"";
                }

                return Results.Ok(new
                {
                    extractedText = text,
                    aiResponse = aiResponse,
                    hasApiKey = hasApiKey
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in /api/analyze: {ex.Message}");
                Console.WriteLine($"   Stack trace: {ex.StackTrace}");
                return Results.Problem(
                    detail: ex.Message,
                    statusCode: 500,
                    title: "Analysis failed"
                );
            }
        });

        Console.WriteLine($"🌐 Web server starting at {url}");
        Console.WriteLine($"🔌 Browser extension can now connect!");
        Console.WriteLine();

        await _app.RunAsync(url);
    }

    public async Task StopAsync()
    {
        if (_app != null)
        {
            await _app.StopAsync();
            await _app.DisposeAsync();
        }
        
        _ocrService.Dispose();
    }
}




