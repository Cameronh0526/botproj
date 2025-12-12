using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ScreenReaderBot;

public class OcrService : IDisposable
{
    private bool _isInitialized = false;

    public OcrService()
    {
        // No setup needed for Vision framework
    }

    public Task InitializeAsync()
    {
        // Check if we're on macOS
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            throw new PlatformNotSupportedException(
                "Vision framework OCR is only available on macOS. " +
                "On other platforms, please use a different OCR implementation.");
        }

        _isInitialized = true;
        return Task.CompletedTask;
    }

    public string ExtractTextFromImage(string imagePath)
    {
        if (!_isInitialized)
        {
            throw new InvalidOperationException("OCR engine not initialized. Call InitializeAsync() first.");
        }

        if (!File.Exists(imagePath))
        {
            throw new FileNotFoundException($"Image file not found: {imagePath}");
        }

        try
        {
            // Use Swift script to leverage Vision framework
            var swiftScript = CreateVisionOcrScript();
            var scriptPath = Path.Combine(Path.GetTempPath(), "ocr_vision.swift");
            File.WriteAllText(scriptPath, swiftScript);

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "swift",
                    Arguments = $"\"{scriptPath}\" \"{imagePath}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            // Clean up temp script
            try { File.Delete(scriptPath); } catch { }

            if (process.ExitCode != 0)
            {
                throw new Exception($"Vision OCR failed: {error}");
            }

            // Parse the output
            var lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            string recognizedText = "";
            float confidence = 0;

            foreach (var line in lines)
            {
                if (line.StartsWith("CONFIDENCE:"))
                {
                    float.TryParse(line.Replace("CONFIDENCE:", "").Trim(), out confidence);
                }
                else if (line.StartsWith("TEXT:"))
                {
                    recognizedText = line.Replace("TEXT:", "").Trim();
                }
                else if (!line.StartsWith("ERROR:"))
                {
                    recognizedText += line + "\n";
                }
            }

            if (confidence > 0)
            {
                Console.WriteLine($"📊 OCR Confidence: {confidence:P0}");
            }

            return recognizedText.Trim();
        }
        catch (Exception ex)
        {
            throw new Exception($"OCR processing failed: {ex.Message}");
        }
    }

    private string CreateVisionOcrScript()
    {
        return @"
import Vision
import AppKit
import Foundation

guard CommandLine.arguments.count > 1 else {
    print(""ERROR: No image path provided"")
    exit(1)
}

let imagePath = CommandLine.arguments[1]

guard let image = NSImage(contentsOfFile: imagePath),
      let cgImage = image.cgImage(forProposedRect: nil, context: nil, hints: nil) else {
    print(""ERROR: Could not load image"")
    exit(1)
}

let request = VNRecognizeTextRequest()
request.recognitionLevel = .accurate
request.usesLanguageCorrection = true

let handler = VNImageRequestHandler(cgImage: cgImage, options: [:])

do {
    try handler.perform([request])
    
    guard let observations = request.results else {
        print(""ERROR: No results"")
        exit(1)
    }
    
    var allText = """"
    var totalConfidence: Float = 0
    var count = 0
    
    for observation in observations {
        guard let candidate = observation.topCandidates(1).first else { continue }
        allText += candidate.string + ""\n""
        totalConfidence += candidate.confidence
        count += 1
    }
    
    let avgConfidence = count > 0 ? totalConfidence / Float(count) : 0
    
    print(""CONFIDENCE:\(avgConfidence)"")
    print(""TEXT:\(allText)"")
    
} catch {
    print(""ERROR: \(error.localizedDescription)"")
    exit(1)
}
";
    }

    public void Dispose()
    {
        _isInitialized = false;
    }
}

