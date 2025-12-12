using Microsoft.Extensions.Configuration;

namespace ScreenReaderBot;

public class ProgramGui
{
    private readonly ScreenCaptureService _screenCapture;
    private readonly OcrService _ocrService;
    private readonly AiChatbotService _chatbot;
    private readonly OverlayService _overlay;
    private readonly string? _apiKey;
    private readonly string _provider;
    private readonly string? _model;

    public ProgramGui(IConfiguration configuration)
    {
        _screenCapture = new ScreenCaptureService();
        _ocrService = new OcrService();
        _apiKey = configuration["ApiSettings:ApiKey"];
        _provider = configuration["ApiSettings:Provider"] ?? "openai";
        _model = configuration["ApiSettings:Model"];
        _model = (_model == "auto" || string.IsNullOrWhiteSpace(_model)) ? null : _model;
        _chatbot = new AiChatbotService(_apiKey, _provider, _model);
        _overlay = new OverlayService();
    }

    public async Task RunAsync()
    {
        // Initialize OCR
        try
        {
            await _overlay.ShowNotificationAsync(
                "Screen Reader Bot",
                "Initializing OCR engine...",
                "Please wait"
            );

            await _ocrService.InitializeAsync();

            await _overlay.ShowNotificationAsync(
                "Screen Reader Bot", 
                "Ready to capture!",
                "Use the menu to start"
            );
        }
        catch (Exception ex)
        {
            await _overlay.ShowAlertAsync($"OCR initialization failed: {ex.Message}", "Error");
            return;
        }

        // Show welcome screen
        await ShowWelcomeScreen();

        // Main loop
        var running = true;
        while (running)
        {
            var choice = await _overlay.ShowPromptAsync(
                "Choose an action:\n\n" +
                "1 - Capture Full Screen\n" +
                "2 - Capture Region (Highlight)\n" +
                "3 - Capture Window\n" +
                "4 - Ask Question\n" +
                "5 - Exit\n\n" +
                "Enter number:",
                "1"
            );

            if (choice == null) break;

            try
            {
                switch (choice.Trim())
                {
                    case "1":
                        await CaptureAndAnalyzeAsync(CaptureMode.FullScreen);
                        break;
                    case "2":
                        await CaptureAndAnalyzeAsync(CaptureMode.Region);
                        break;
                    case "3":
                        await CaptureAndAnalyzeAsync(CaptureMode.Window);
                        break;
                    case "4":
                        await QueryWithCaptureAsync();
                        break;
                    case "5":
                    case "exit":
                    case "quit":
                        running = false;
                        break;
                    default:
                        await _overlay.ShowNotificationAsync(
                            "Invalid Choice",
                            "Please enter a number 1-5"
                        );
                        break;
                }
            }
            catch (Exception ex)
            {
                await _overlay.ShowNotificationAsync(
                    "Error",
                    ex.Message,
                    "Operation failed"
                );
            }
        }

        // Cleanup
        _ocrService.Dispose();
        _overlay.Cleanup();
        _screenCapture.CleanupOldScreenshots();

        await _overlay.ShowNotificationAsync(
            "Screen Reader Bot",
            "Goodbye!",
            "Session ended"
        );
    }

    private async Task ShowWelcomeScreen()
    {
        var hasApiKey = !string.IsNullOrWhiteSpace(_apiKey) && _apiKey != "your-api-key-here";
        var modeInfo = hasApiKey 
            ? $"✅ AI Provider: {_provider.ToUpper()}" 
            : "⚠️ Demo Mode (No API key configured)";

        await _overlay.ShowNotificationAsync(
            "🤖 Screen Reader Bot",
            "Application started successfully!",
            modeInfo
        );
    }

    private async Task CaptureAndAnalyzeAsync(CaptureMode mode)
    {
        await _overlay.ShowNotificationAsync(
            "Screen Reader",
            $"Capturing {mode}...",
            "Please wait"
        );

        string imagePath = mode switch
        {
            CaptureMode.FullScreen => await _screenCapture.CaptureFullScreenAsync(),
            CaptureMode.Region => await _screenCapture.CaptureSelectedRegionAsync(),
            CaptureMode.Window => await _screenCapture.CaptureWindowAsync(),
            _ => throw new ArgumentException("Invalid capture mode")
        };

        await _overlay.ShowNotificationAsync(
            "Screen Reader",
            "Extracting text from image...",
            "OCR in progress"
        );

        var extractedText = _ocrService.ExtractTextFromImage(imagePath);

        if (string.IsNullOrWhiteSpace(extractedText))
        {
            await _overlay.ShowAlertAsync("No text found in the image.", "No Text Detected");
            return;
        }

        // Check if we should get AI response
        var hasApiKey = !string.IsNullOrWhiteSpace(_apiKey) && _apiKey != "your-api-key-here";
        
        if (hasApiKey)
        {
            await _overlay.ShowNotificationAsync(
                "AI Analysis",
                "Getting AI response...",
                "Please wait"
            );

            var response = await _chatbot.GetResponseAsync(extractedText);
            await _overlay.ShowResultsWindowAsync(extractedText, response);
        }
        else
        {
            // Demo mode - just show extracted text
            await _overlay.ShowResultsWindowAsync(
                extractedText, 
                "[DEMO MODE - No API key configured]\n\n" +
                "This is the text extracted from your screen using OCR.\n\n" +
                "To get AI-powered analysis, configure your API key:\n" +
                "dotnet user-secrets set \"ApiSettings:ApiKey\" \"your-key\""
            );
        }
    }

    private async Task QueryWithCaptureAsync()
    {
        var query = await _overlay.ShowPromptAsync(
            "What question do you want to ask about the screen content?",
            "What is this about?"
        );

        if (string.IsNullOrWhiteSpace(query))
        {
            await _overlay.ShowNotificationAsync("Cancelled", "No question provided");
            return;
        }

        var modeChoice = await _overlay.ShowPromptAsync(
            "Choose capture mode:\n\n" +
            "1 - Full Screen\n" +
            "2 - Region (Highlight)\n" +
            "3 - Window\n\n" +
            "Enter number:",
            "2"
        );

        var mode = modeChoice switch
        {
            "1" => CaptureMode.FullScreen,
            "2" => CaptureMode.Region,
            "3" => CaptureMode.Window,
            _ => CaptureMode.Region
        };

        await _overlay.ShowNotificationAsync(
            "Screen Reader",
            $"Capturing {mode}...",
            "Your question: " + query
        );

        string imagePath = mode switch
        {
            CaptureMode.FullScreen => await _screenCapture.CaptureFullScreenAsync(),
            CaptureMode.Region => await _screenCapture.CaptureSelectedRegionAsync(),
            CaptureMode.Window => await _screenCapture.CaptureWindowAsync(),
            _ => throw new ArgumentException("Invalid capture mode")
        };

        await _overlay.ShowNotificationAsync(
            "Screen Reader",
            "Extracting text...",
            "OCR in progress"
        );

        var extractedText = _ocrService.ExtractTextFromImage(imagePath);

        if (string.IsNullOrWhiteSpace(extractedText))
        {
            await _overlay.ShowAlertAsync("No text found in the image.", "No Text Detected");
            return;
        }

        await _overlay.ShowNotificationAsync(
            "AI Analysis",
            "Processing your question...",
            "Getting AI response"
        );

        var response = await _chatbot.GetResponseAsync(extractedText, query);
        await _overlay.ShowResultsWindowAsync(extractedText, response);
    }

    private enum CaptureMode
    {
        FullScreen,
        Region,
        Window
    }
}

