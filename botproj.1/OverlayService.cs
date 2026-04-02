using System.Diagnostics;

namespace ScreenReaderBot;

/// <summary>
/// Service to display on-screen overlays and notifications
/// </summary>
public class OverlayService
{
    private readonly string _tempHtmlPath;

    public OverlayService()
    {
        _tempHtmlPath = Path.Combine(Path.GetTempPath(), "screen_reader_overlay.html");
    }

    /// <summary>
    /// Show a notification using macOS notification center
    /// </summary>
    public async Task ShowNotificationAsync(string title, string message, string? subtitle = null)
    {
        var subtitleArg = subtitle != null ? $"-subtitle '{subtitle}'" : "";
        var command = $"osascript -e 'display notification \"{EscapeForAppleScript(message)}\" with title \"{EscapeForAppleScript(title)}\" {subtitleArg}'";
        
        await ExecuteCommandAsync(command);
    }

    /// <summary>
    /// Show extracted text in an overlay window
    /// </summary>
    public async Task ShowTextOverlayAsync(string text, string? aiResponse = null)
    {
        var html = GenerateOverlayHtml(text, aiResponse);
        await File.WriteAllTextAsync(_tempHtmlPath, html);
        
        // Open in default browser with a small window
        var command = $"open -a Safari '{_tempHtmlPath}'";
        await ExecuteCommandAsync(command);
    }

    /// <summary>
    /// Show results in a beautiful floating window
    /// </summary>
    public async Task ShowResultsWindowAsync(string extractedText, string aiResponse, float confidence = 0)
    {
        var html = GenerateResultsHtml(extractedText, aiResponse, confidence);
        await File.WriteAllTextAsync(_tempHtmlPath, html);
        
        await ExecuteCommandAsync($"open '{_tempHtmlPath}'");
    }

    /// <summary>
    /// Show a simple alert dialog
    /// </summary>
    public async Task ShowAlertAsync(string message, string title = "Screen Reader Bot")
    {
        var command = $"osascript -e 'display dialog \"{EscapeForAppleScript(message)}\" with title \"{EscapeForAppleScript(title)}\" buttons {{\"OK\"}} default button \"OK\"'";
        await ExecuteCommandAsync(command);
    }

    /// <summary>
    /// Show a prompt to get user input
    /// </summary>
    public async Task<string?> ShowPromptAsync(string message, string defaultValue = "")
    {
        var command = $"osascript -e 'text returned of (display dialog \"{EscapeForAppleScript(message)}\" default answer \"{EscapeForAppleScript(defaultValue)}\")'";
        
        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = "/bin/bash",
                Arguments = $"-c \"{command}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };

        process.Start();
        var output = await process.StandardOutput.ReadToEndAsync();
        await process.WaitForExitAsync();

        return process.ExitCode == 0 ? output.Trim() : null;
    }

    private string GenerateOverlayHtml(string text, string? aiResponse)
    {
        var aiSection = aiResponse != null ? $@"
            <div class='ai-response'>
                <h3>AI Analysis</h3>
                <div class='content'>{EscapeHtml(aiResponse)}</div>
            </div>
        " : "";

        return $@"<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <title>Screen Reader Results</title>
    <style>
        body {{
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            margin: 0;
            padding: 20px;
            min-height: 100vh;
        }}
        .container {{
            max-width: 800px;
            margin: 0 auto;
            background: white;
            border-radius: 20px;
            box-shadow: 0 20px 60px rgba(0,0,0,0.3);
            padding: 30px;
        }}
        h2 {{
            color: #667eea;
            margin-top: 0;
            font-size: 24px;
        }}
        h3 {{
            color: #764ba2;
            font-size: 18px;
            margin-top: 25px;
        }}
        .extracted-text {{
            background: #f7f7f7;
            padding: 20px;
            border-radius: 10px;
            margin: 15px 0;
            border-left: 4px solid #667eea;
            white-space: pre-wrap;
            font-family: 'Monaco', 'Courier New', monospace;
            font-size: 14px;
        }}
        .ai-response {{
            background: #e8f5e9;
            padding: 20px;
            border-radius: 10px;
            margin: 15px 0;
            border-left: 4px solid #4caf50;
        }}
        .content {{
            white-space: pre-wrap;
            line-height: 1.6;
        }}
        .timestamp {{
            color: #999;
            font-size: 12px;
            margin-top: 20px;
            text-align: right;
        }}
    </style>
</head>
<body>
    <div class='container'>
        <h2>Screen capture results</h2>
        <h3>Extracted text</h3>
        <div class='extracted-text'>{EscapeHtml(text)}</div>
        {aiSection}
        <div class='timestamp'>Captured at {DateTime.Now:yyyy-MM-dd HH:mm:ss}</div>
    </div>
</body>
</html>";
    }

    private string GenerateResultsHtml(string extractedText, string aiResponse, float confidence)
    {
        var confidenceBar = confidence > 0 ? $@"
            <div class='confidence'>
                <div class='confidence-label'>OCR Confidence: {confidence:P0}</div>
                <div class='confidence-bar'>
                    <div class='confidence-fill' style='width: {confidence * 100}%'></div>
                </div>
            </div>
        " : "";

        return $@"<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <title>Screen Reader - AI Analysis</title>
    <style>
        * {{ box-sizing: border-box; }}
        body {{
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
            background: #1a1a2e;
            color: #eee;
            margin: 0;
            padding: 20px;
            line-height: 1.6;
        }}
        .container {{
            max-width: 900px;
            margin: 0 auto;
        }}
        .header {{
            text-align: center;
            margin-bottom: 30px;
        }}
        .header h1 {{
            font-size: 32px;
            margin: 0;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
        }}
        .card {{
            background: #16213e;
            border-radius: 15px;
            padding: 25px;
            margin-bottom: 20px;
            box-shadow: 0 10px 30px rgba(0,0,0,0.3);
        }}
        .card-title {{
            font-size: 20px;
            font-weight: 600;
            margin-bottom: 15px;
            color: #667eea;
            display: flex;
            align-items: center;
            gap: 10px;
        }}
        .extracted-text {{
            background: #0f3460;
            padding: 20px;
            border-radius: 10px;
            font-family: 'Monaco', 'Courier New', monospace;
            font-size: 13px;
            white-space: pre-wrap;
            max-height: 300px;
            overflow-y: auto;
            border: 1px solid #667eea;
        }}
        .ai-response {{
            background: #1a472a;
            padding: 20px;
            border-radius: 10px;
            white-space: pre-wrap;
            border: 1px solid #4caf50;
        }}
        .confidence {{
            margin-top: 15px;
        }}
        .confidence-label {{
            font-size: 14px;
            margin-bottom: 8px;
            color: #aaa;
        }}
        .confidence-bar {{
            height: 8px;
            background: #0f3460;
            border-radius: 10px;
            overflow: hidden;
        }}
        .confidence-fill {{
            height: 100%;
            background: linear-gradient(90deg, #667eea 0%, #764ba2 100%);
            transition: width 0.3s ease;
        }}
        .timestamp {{
            text-align: center;
            color: #666;
            font-size: 12px;
            margin-top: 20px;
        }}
        .close-btn {{
            position: fixed;
            top: 20px;
            right: 20px;
            background: #667eea;
            color: white;
            border: none;
            border-radius: 50%;
            width: 40px;
            height: 40px;
            cursor: pointer;
            font-size: 20px;
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.4);
        }}
        .close-btn:hover {{
            background: #764ba2;
        }}
    </style>
</head>
<body>
    <button class='close-btn' onclick='window.close()' aria-label='Close'>X</button>
    <div class='container'>
        <div class='header'>
            <h1>Screen Reader AI</h1>
        </div>
        
        <div class='card'>
            <div class='card-title'>Extracted text</div>
            <div class='extracted-text'>{EscapeHtml(extractedText)}</div>
            {confidenceBar}
        </div>
        
        <div class='card'>
            <div class='card-title'>AI analysis</div>
            <div class='ai-response'>{EscapeHtml(aiResponse)}</div>
        </div>
        
        <div class='timestamp'>
            Generated on {DateTime.Now:MMMM dd, yyyy 'at' HH:mm:ss}
        </div>
    </div>
</body>
</html>";
    }

    private string EscapeHtml(string text)
    {
        return text
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&#39;")
            .Replace("\n", "<br>");
    }

    private string EscapeForAppleScript(string text)
    {
        return text
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"")
            .Replace("\n", " ")
            .Replace("\r", "");
    }

    private async Task ExecuteCommandAsync(string command)
    {
        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = "/bin/bash",
                Arguments = $"-c \"{command}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };

        process.Start();
        await process.WaitForExitAsync();
    }

    public void Cleanup()
    {
        try
        {
            if (File.Exists(_tempHtmlPath))
            {
                File.Delete(_tempHtmlPath);
            }
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}





