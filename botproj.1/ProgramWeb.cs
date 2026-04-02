using Microsoft.Extensions.Configuration;

namespace ScreenReaderBot;

public class ProgramWeb
{
    public static async Task Main(string[] args)
    {
        // Build configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddUserSecrets<Program>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        // Display welcome message
        Console.Clear();
        Console.WriteLine("╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║     AI Screen Reader - Web Mode                      ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        Console.WriteLine();

        var apiKey = configuration["ApiSettings:ApiKey"];
        var provider = configuration["ApiSettings:Provider"] ?? "openai";
        var model = configuration["ApiSettings:Model"];

        if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "your-api-key-here")
        {
            Console.WriteLine("No API key configured. Running in DEMO mode.");
            Console.WriteLine("   Configure ApiKey for AI responses.");
        }
        else
        {
            var modelInfo = (model == "auto" || string.IsNullOrWhiteSpace(model)) 
                ? (provider == "anthropic" ? "claude-3-5-sonnet-20241022" : "gpt-4o")
                : model;
            Console.WriteLine($"AI Provider: {provider.ToUpper()}");
            Console.WriteLine($"Model: {modelInfo}");
        }

        Console.WriteLine();
        Console.WriteLine("Next steps:");
        Console.WriteLine("   1. Install the browser extension from: browser-extension/");
        Console.WriteLine("   2. Visit any webpage");
        Console.WriteLine("   3. Select text and right-click → 'Analyze with AI'");
        Console.WriteLine("   4. Or use the extension keyboard shortcut (see manifest)");
        Console.WriteLine();
        Console.WriteLine("Press Ctrl+C to stop the server");
        Console.WriteLine("═══════════════════════════════════════════════════════");
        Console.WriteLine();

        // Start web server
        var server = new WebServer(configuration);
        
        try
        {
            await server.StartAsync("http://localhost:5000");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error starting server: {ex.Message}");
        }
        finally
        {
            await server.StopAsync();
        }
    }
}





