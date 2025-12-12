using Microsoft.Extensions.Configuration;
using ScreenReaderBot;

// Check if user wants web mode
if (args.Contains("--web") || args.Contains("-w"))
{
    await ProgramWeb.Main(args);
    return;
}

// Build configuration
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: true)
    .AddUserSecrets<Program>(optional: true)
    .AddEnvironmentVariables()
    .Build();

// Initialize services
var screenCapture = new ScreenCaptureService();
var ocrService = new OcrService();
var apiKey = configuration["ApiSettings:ApiKey"];
var provider = configuration["ApiSettings:Provider"] ?? "openai";
var model = configuration["ApiSettings:Model"];
model = (model == "auto" || string.IsNullOrWhiteSpace(model)) ? null : model;
var chatbot = new AiChatbotService(apiKey, provider, model);

// Display welcome message
Console.Clear();
Console.WriteLine("╔════════════════════════════════════════════════════════╗");
Console.WriteLine("║        🤖 AI Screen Reader Chatbot 🖥️                ║");
Console.WriteLine("╚════════════════════════════════════════════════════════╝");
Console.WriteLine();

// Initialize OCR
try
{
    Console.WriteLine("🔧 Initializing OCR engine...");
    await ocrService.InitializeAsync();
    Console.WriteLine("✅ OCR engine ready!");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ OCR initialization failed: {ex.Message}");
    Console.WriteLine("Press any key to exit...");
    Console.ReadKey();
    return;
}

Console.WriteLine();
if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "your-api-key-here")
{
    Console.WriteLine("⚠️  No API key configured. Running in DEMO mode.");
    Console.WriteLine("   Configure ApiKey in appsettings.json for AI responses.");
}
else
{
    var modelInfo = model ?? (provider == "anthropic" ? "claude-3-5-sonnet-20241022" : "gpt-4o");
    Console.WriteLine($"✅ AI Provider: {provider.ToUpper()}");
    Console.WriteLine($"✅ Model: {modelInfo}");
}

Console.WriteLine();
ShowHelp();

// Main loop
var running = true;
while (running)
{
    Console.WriteLine();
    Console.Write("💬 > ");
    var input = Console.ReadLine()?.Trim().ToLower();

    if (string.IsNullOrWhiteSpace(input))
        continue;

    try
    {
        switch (input)
        {
            case "help":
            case "h":
                ShowHelp();
                break;

            case "capture":
            case "c":
                await CaptureAndAnalyze(screenCapture, ocrService, chatbot, CaptureMode.FullScreen);
                break;

            case "region":
            case "r":
                await CaptureAndAnalyze(screenCapture, ocrService, chatbot, CaptureMode.Region);
                break;

            case "window":
            case "w":
                await CaptureAndAnalyze(screenCapture, ocrService, chatbot, CaptureMode.Window);
                break;

            case "query":
            case "q":
                await QueryWithScreenCapture(screenCapture, ocrService, chatbot);
                break;

            case "clear":
                chatbot.ClearHistory();
                Console.WriteLine("✅ Conversation history cleared.");
                break;

            case "history":
                Console.WriteLine($"📜 Conversation history: {chatbot.GetHistoryCount()} messages");
                break;

            case "cleanup":
                screenCapture.CleanupOldScreenshots();
                Console.WriteLine("✅ Old screenshots cleaned up.");
                break;

            case "exit":
            case "quit":
            case "x":
                running = false;
                Console.WriteLine("👋 Goodbye!");
                break;

            default:
                Console.WriteLine($"❓ Unknown command: '{input}'. Type 'help' for available commands.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error: {ex.Message}");
    }
}

// Cleanup
ocrService.Dispose();
screenCapture.CleanupOldScreenshots();

void ShowHelp()
{
    Console.WriteLine("Available Commands:");
    Console.WriteLine("  capture, c   - Capture full screen and analyze");
    Console.WriteLine("  region, r    - Select a region to capture and analyze");
    Console.WriteLine("  window, w    - Select a window to capture and analyze");
    Console.WriteLine("  query, q     - Capture screen with a custom question");
    Console.WriteLine("  clear        - Clear conversation history");
    Console.WriteLine("  history      - Show conversation history count");
    Console.WriteLine("  cleanup      - Remove old screenshots");
    Console.WriteLine("  help, h      - Show this help message");
    Console.WriteLine("  exit, quit, x - Exit the application");
}

async Task CaptureAndAnalyze(
    ScreenCaptureService capture,
    OcrService ocr,
    AiChatbotService bot,
    CaptureMode mode)
{
    Console.WriteLine();
    Console.WriteLine($"📸 Capturing {mode}...");

    string imagePath = mode switch
    {
        CaptureMode.FullScreen => await capture.CaptureFullScreenAsync(),
        CaptureMode.Region => await capture.CaptureSelectedRegionAsync(),
        CaptureMode.Window => await capture.CaptureWindowAsync(),
        _ => throw new ArgumentException("Invalid capture mode")
    };

    Console.WriteLine($"✅ Screenshot saved: {imagePath}");
    Console.WriteLine("🔍 Extracting text from image...");

    var extractedText = ocr.ExtractTextFromImage(imagePath);

    if (string.IsNullOrWhiteSpace(extractedText))
    {
        Console.WriteLine("⚠️  No text found in the image.");
        return;
    }

    Console.WriteLine($"✅ Extracted {extractedText.Length} characters");
    Console.WriteLine();
    Console.WriteLine("📝 Extracted Text Preview:");
    Console.WriteLine("─────────────────────────────────────────");
    var preview = extractedText.Length > 500 ? extractedText.Substring(0, 500) + "..." : extractedText;
    Console.WriteLine(preview);
    Console.WriteLine("─────────────────────────────────────────");
    Console.WriteLine();
    Console.WriteLine("🤖 Getting AI response...");

    var response = await bot.GetResponseAsync(extractedText);

    Console.WriteLine();
    Console.WriteLine("💡 AI Response:");
    Console.WriteLine("═════════════════════════════════════════");
    Console.WriteLine(response);
    Console.WriteLine("═════════════════════════════════════════");
}

async Task QueryWithScreenCapture(
    ScreenCaptureService capture,
    OcrService ocr,
    AiChatbotService bot)
{
    Console.WriteLine();
    Console.Write("❓ Enter your question: ");
    var query = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(query))
    {
        Console.WriteLine("⚠️  No question provided.");
        return;
    }

    Console.WriteLine();
    Console.WriteLine("📸 Choose capture mode:");
    Console.WriteLine("  1. Full screen");
    Console.WriteLine("  2. Select region");
    Console.WriteLine("  3. Select window");
    Console.Write("Enter choice (1-3): ");

    var choice = Console.ReadLine();
    var mode = choice switch
    {
        "1" => CaptureMode.FullScreen,
        "2" => CaptureMode.Region,
        "3" => CaptureMode.Window,
        _ => CaptureMode.FullScreen
    };

    Console.WriteLine();
    Console.WriteLine($"📸 Capturing {mode}...");

    string imagePath = mode switch
    {
        CaptureMode.FullScreen => await capture.CaptureFullScreenAsync(),
        CaptureMode.Region => await capture.CaptureSelectedRegionAsync(),
        CaptureMode.Window => await capture.CaptureWindowAsync(),
        _ => throw new ArgumentException("Invalid capture mode")
    };

    Console.WriteLine($"✅ Screenshot saved: {imagePath}");
    Console.WriteLine("🔍 Extracting text from image...");

    var extractedText = ocr.ExtractTextFromImage(imagePath);

    if (string.IsNullOrWhiteSpace(extractedText))
    {
        Console.WriteLine("⚠️  No text found in the image.");
        return;
    }

    Console.WriteLine($"✅ Extracted {extractedText.Length} characters");
    Console.WriteLine("🤖 Getting AI response...");

    var response = await bot.GetResponseAsync(extractedText, query);

    Console.WriteLine();
    Console.WriteLine("💡 AI Response:");
    Console.WriteLine("═════════════════════════════════════════");
    Console.WriteLine(response);
    Console.WriteLine("═════════════════════════════════════════");
}

enum CaptureMode
{
    FullScreen,
    Region,
    Window
}

// Make Program class partial so user secrets can work
public partial class Program { }
