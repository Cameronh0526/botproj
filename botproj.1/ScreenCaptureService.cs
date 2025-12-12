using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ScreenReaderBot;

public class ScreenCaptureService
{
    private readonly string _tempFolder;

    public ScreenCaptureService()
    {
        _tempFolder = Path.Combine(Path.GetTempPath(), "ScreenReaderBot");
        Directory.CreateDirectory(_tempFolder);
    }

    /// <summary>
    /// Captures the entire screen and returns the path to the saved image
    /// </summary>
    public async Task<string> CaptureFullScreenAsync()
    {
        var imagePath = Path.Combine(_tempFolder, $"screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.png");

        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            // macOS: Use screencapture command
            await ExecuteCommandAsync($"screencapture -x \"{imagePath}\"");
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            // Windows: Use System.Drawing (fallback)
            CaptureScreenWindows(imagePath);
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            // Linux: Use scrot or import
            try
            {
                await ExecuteCommandAsync($"scrot \"{imagePath}\"");
            }
            catch
            {
                await ExecuteCommandAsync($"import -window root \"{imagePath}\"");
            }
        }

        return imagePath;
    }

    /// <summary>
    /// Captures a selected region interactively (user can select area with mouse)
    /// </summary>
    public async Task<string> CaptureSelectedRegionAsync()
    {
        var imagePath = Path.Combine(_tempFolder, $"screenshot_region_{DateTime.Now:yyyyMMdd_HHmmss}.png");

        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            // macOS: Interactive selection mode (-i flag)
            Console.WriteLine("🖱️  Please select the region on your screen...");
            await ExecuteCommandAsync($"screencapture -i \"{imagePath}\"");
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            Console.WriteLine("⚠️  Region selection not yet implemented for Windows. Capturing full screen instead.");
            CaptureScreenWindows(imagePath);
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            Console.WriteLine("🖱️  Please select the region on your screen...");
            await ExecuteCommandAsync($"scrot -s \"{imagePath}\"");
        }

        return imagePath;
    }

    /// <summary>
    /// Captures a specific window interactively
    /// </summary>
    public async Task<string> CaptureWindowAsync()
    {
        var imagePath = Path.Combine(_tempFolder, $"screenshot_window_{DateTime.Now:yyyyMMdd_HHmmss}.png");

        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            // macOS: Window selection mode (-w flag) with interactive selection (-i)
            Console.WriteLine("🖱️  Click on the window you want to capture...");
            await ExecuteCommandAsync($"screencapture -w -i \"{imagePath}\"");
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            Console.WriteLine("⚠️  Window selection not yet implemented for Windows. Capturing full screen instead.");
            CaptureScreenWindows(imagePath);
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            Console.WriteLine("🖱️  Click on the window you want to capture...");
            await ExecuteCommandAsync($"import \"{imagePath}\"");
        }

        return imagePath;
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

        if (process.ExitCode != 0)
        {
            var error = await process.StandardError.ReadToEndAsync();
            throw new Exception($"Screen capture failed: {error}");
        }
    }

    private void CaptureScreenWindows(string imagePath)
    {
        // Fallback for Windows using System.Drawing
        // Note: This requires proper permissions and may not work in all scenarios
        throw new NotImplementedException("Windows screen capture requires additional setup. Please install a screen capture tool.");
    }

    public void CleanupOldScreenshots(int daysOld = 1)
    {
        if (!Directory.Exists(_tempFolder)) return;

        var cutoffDate = DateTime.Now.AddDays(-daysOld);
        var oldFiles = Directory.GetFiles(_tempFolder)
            .Where(f => File.GetCreationTime(f) < cutoffDate);

        foreach (var file in oldFiles)
        {
            try
            {
                File.Delete(file);
            }
            catch
            {
                // Ignore cleanup errors
            }
        }
    }
}

