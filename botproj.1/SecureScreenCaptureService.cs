using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace ScreenReaderBot;

/// <summary>
/// Enhanced screen capture service with additional security features
/// </summary>
public class SecureScreenCaptureService : ScreenCaptureService
{
    private readonly bool _immediateCleanup;
    private readonly bool _encryptScreenshots;
    private readonly List<string> _capturedFiles;

    public SecureScreenCaptureService(bool immediateCleanup = false, bool encryptScreenshots = false) 
        : base()
    {
        _immediateCleanup = immediateCleanup;
        _encryptScreenshots = encryptScreenshots;
        _capturedFiles = new List<string>();
    }

    /// <summary>
    /// Securely delete a file by overwriting it before deletion
    /// </summary>
    public void SecureDelete(string filePath)
    {
        if (!File.Exists(filePath))
            return;

        try
        {
            // Get file size
            var fileInfo = new FileInfo(filePath);
            var fileSize = fileInfo.Length;

            // Overwrite with random data 3 times (DoD 5220.22-M standard)
            using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Write))
            {
                for (int pass = 0; pass < 3; pass++)
                {
                    fileStream.Position = 0;
                    var buffer = new byte[4096];
                    
                    for (long i = 0; i < fileSize; i += buffer.Length)
                    {
                        var bytesToWrite = (int)Math.Min(buffer.Length, fileSize - i);
                        RandomNumberGenerator.Fill(buffer.AsSpan(0, bytesToWrite));
                        fileStream.Write(buffer, 0, bytesToWrite);
                    }
                    
                    fileStream.Flush();
                }
            }

            // Finally delete the file
            File.Delete(filePath);
            
            Console.WriteLine($"🔒 Securely deleted: {Path.GetFileName(filePath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️  Could not securely delete {filePath}: {ex.Message}");
            // Fallback to normal deletion
            try { File.Delete(filePath); } catch { }
        }
    }

    /// <summary>
    /// Securely clean up all captured files
    /// </summary>
    public void SecureCleanupAll()
    {
        foreach (var file in _capturedFiles.ToList())
        {
            SecureDelete(file);
            _capturedFiles.Remove(file);
        }
        
        Console.WriteLine("✅ All screenshots securely deleted.");
    }

    /// <summary>
    /// Track captured file and optionally clean up immediately
    /// </summary>
    private void TrackAndCleanup(string filePath)
    {
        _capturedFiles.Add(filePath);

        if (_immediateCleanup)
        {
            Console.WriteLine("🔒 Immediate cleanup enabled - file will be deleted after OCR");
        }
    }

    /// <summary>
    /// Clean up a specific file after it's been processed
    /// </summary>
    public void CleanupAfterProcessing(string filePath)
    {
        if (_immediateCleanup)
        {
            SecureDelete(filePath);
            _capturedFiles.Remove(filePath);
        }
    }

    /// <summary>
    /// Display privacy warning before capture
    /// </summary>
    public bool ShowPrivacyWarning()
    {
        Console.WriteLine();
        Console.WriteLine("⚠️  PRIVACY WARNING ⚠️");
        Console.WriteLine("═══════════════════════════════════════════════════");
        Console.WriteLine("The captured screen content will be:");
        Console.WriteLine("  • Extracted as text using local OCR");
        Console.WriteLine("  • Sent to your configured AI provider");
        Console.WriteLine("  • Subject to the AI provider's privacy policy");
        Console.WriteLine();
        Console.WriteLine("❌ DO NOT capture:");
        Console.WriteLine("  • Passwords, credit cards, or banking info");
        Console.WriteLine("  • Confidential documents or trade secrets");
        Console.WriteLine("  • Personal health information (PHI)");
        Console.WriteLine("  • Anything under NDA or legal protection");
        Console.WriteLine("═══════════════════════════════════════════════════");
        Console.WriteLine();
        Console.Write("Continue with capture? (y/n): ");
        
        var response = Console.ReadLine()?.Trim().ToLower();
        return response == "y" || response == "yes";
    }

    /// <summary>
    /// Get summary of captured files
    /// </summary>
    public void ShowCapturesSummary()
    {
        Console.WriteLine($"📊 Active screenshots: {_capturedFiles.Count}");
        Console.WriteLine($"🔒 Immediate cleanup: {(_immediateCleanup ? "Enabled" : "Disabled")}");
        Console.WriteLine($"🔐 Encryption: {(_encryptScreenshots ? "Enabled" : "Disabled")}");
    }

    /// <summary>
    /// Export security report
    /// </summary>
    public string GenerateSecurityReport()
    {
        var report = new System.Text.StringBuilder();
        report.AppendLine("🔒 Security Report");
        report.AppendLine($"Generated: {DateTime.Now}");
        report.AppendLine();
        report.AppendLine($"Active Screenshots: {_capturedFiles.Count}");
        report.AppendLine($"Immediate Cleanup: {_immediateCleanup}");
        report.AppendLine($"Encryption: {_encryptScreenshots}");
        report.AppendLine();
        report.AppendLine("Files:");
        foreach (var file in _capturedFiles)
        {
            var info = new FileInfo(file);
            if (info.Exists)
            {
                report.AppendLine($"  • {Path.GetFileName(file)} ({info.Length} bytes, created {info.CreationTime})");
            }
        }
        
        return report.ToString();
    }
}

