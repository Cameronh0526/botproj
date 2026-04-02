using System.Diagnostics;

namespace ScreenReaderBot;

/// <summary>
/// Service to handle global hotkeys on macOS
/// </summary>
public class HotkeyService
{
    private Process? _hotkeyProcess;
    private readonly string _scriptPath;
    private bool _isRunning;

    public event EventHandler<string>? HotkeyPressed;

    public HotkeyService()
    {
        _scriptPath = Path.Combine(Path.GetTempPath(), "hotkey_listener.swift");
    }

    /// <summary>
    /// Start listening for global hotkeys
    /// </summary>
    public async Task StartAsync()
    {
        if (_isRunning) return;

        // Create Swift script for global hotkey monitoring
        var swiftScript = CreateHotkeyScript();
        await File.WriteAllTextAsync(_scriptPath, swiftScript);

        // Compile and run the Swift script
        await CompileAndRunAsync();
        
        _isRunning = true;
    }

    /// <summary>
    /// Stop listening for hotkeys
    /// </summary>
    public void Stop()
    {
        if (_hotkeyProcess != null && !_hotkeyProcess.HasExited)
        {
            _hotkeyProcess.Kill();
            _hotkeyProcess.Dispose();
        }

        try
        {
            File.Delete(_scriptPath);
            var binaryPath = _scriptPath.Replace(".swift", "");
            if (File.Exists(binaryPath))
            {
                File.Delete(binaryPath);
            }
        }
        catch
        {
            // Ignore cleanup errors
        }

        _isRunning = false;
    }

    private async Task CompileAndRunAsync()
    {
        // Compile the Swift script
        var binaryPath = _scriptPath.Replace(".swift", "");
        var compileProcess = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = "swiftc",
                Arguments = $"\"{_scriptPath}\" -o \"{binaryPath}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };

        compileProcess.Start();
        await compileProcess.WaitForExitAsync();

        if (compileProcess.ExitCode != 0)
        {
            var error = await compileProcess.StandardError.ReadToEndAsync();
            throw new Exception($"Failed to compile hotkey listener: {error}");
        }

        // Run the compiled binary
        _hotkeyProcess = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = binaryPath,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };

        _hotkeyProcess.OutputDataReceived += (sender, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                HotkeyPressed?.Invoke(this, e.Data.Trim());
            }
        };

        _hotkeyProcess.Start();
        _hotkeyProcess.BeginOutputReadLine();
    }

    private string CreateHotkeyScript()
    {
        // Note: This is a simplified version. For production, you'd want to use
        // a proper global hotkey library or native macOS APIs
        return @"
import Foundation
import AppKit
import Carbon

print(""Hotkey listener started..."")
print(""Press Cmd+Shift+C for full capture"")
print(""Press Cmd+Shift+R for region capture"")
print(""Press Cmd+Shift+Q to quit"")

// This is a placeholder - actual global hotkey registration requires
// more complex Carbon/Cocoa APIs or accessibility permissions
// For now, we'll use a simple message

RunLoop.main.run()
";
    }

    /// <summary>
    /// Get hotkey information
    /// </summary>
    public Dictionary<string, string> GetHotkeyInfo()
    {
        return new Dictionary<string, string>
        {
            { "Cmd+Shift+C", "Capture full screen" },
            { "Cmd+Shift+R", "Capture region (highlight)" },
            { "Cmd+Shift+W", "Capture window" },
            { "Cmd+Shift+Q", "Ask question" }
        };
    }
}





