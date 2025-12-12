# 🤖 AI Screen Reader Chatbot

An intelligent screen reading assistant that captures your screen, extracts text using OCR, and provides AI-powered insights and answers to your questions.

## 🔒 Security & Privacy Notice

**⚠️ IMPORTANT**: This application sends extracted text to third-party AI services (OpenAI/Anthropic). Please review [SECURITY.md](SECURITY.md) before using with any sensitive content.

**Quick Security Summary:**
- ✅ Screenshots stay local (auto-deleted after 1 day)
- ✅ Only text (not images) sent to AI providers
- ⚠️ Text content subject to AI provider privacy policies
- ❌ Do NOT capture passwords, banking info, or confidential data

👉 **Read the full [Security & Privacy Guide](SECURITY.md)**

## ✨ Features

- **📸 Multiple Capture Modes**
  - Full screen capture
  - Interactive region selection (highlight specific areas)
  - Window-specific capture

- **🔍 OCR Text Extraction**
  - Powered by Apple Vision Framework (native macOS)
  - Fast and accurate text extraction from screenshots
  - Confidence scoring for accuracy
  - No external dependencies required

- **🤖 AI-Powered Analysis**
  - Support for OpenAI (GPT-4)
  - Support for Anthropic (Claude)
  - Conversational context maintained across interactions
  - Demo mode available without API key

- **💬 Interactive Commands**
  - Simple command-line interface
  - Ask specific questions about screen content
  - Clear conversation history
  - Automatic cleanup of old screenshots

## 🚀 Getting Started

### Prerequisites

- .NET 9.0 SDK or later
- **macOS** (required for Vision Framework OCR)
- An API key from OpenAI or Anthropic (optional for demo mode)

### Installation

1. Clone or download this repository

2. Restore NuGet packages:
```bash
cd /Users/cameronhill/botproj.1
dotnet restore
```

3. Configure your API key (optional):

**Option A: Using appsettings.json**
Edit `appsettings.json`:
```json
{
  "ApiSettings": {
    "Provider": "openai",
    "ApiKey": "your-actual-api-key-here"
  }
}
```

**Option B: Using User Secrets (recommended for development)**
```bash
dotnet user-secrets init
dotnet user-secrets set "ApiSettings:ApiKey" "your-actual-api-key-here"
dotnet user-secrets set "ApiSettings:Provider" "openai"
```

**Option C: Using Environment Variables**
```bash
export ApiSettings__ApiKey="your-actual-api-key-here"
export ApiSettings__Provider="openai"
```

### Supported AI Providers

- **OpenAI**: Set `Provider` to `openai` (uses GPT-4o-mini)
- **Anthropic**: Set `Provider` to `anthropic` (uses Claude 3.5 Sonnet)

### Running the Application

```bash
dotnet run
```

The application uses Apple's native Vision framework - no additional setup required!

## 📖 Usage

### Available Commands

Once the application is running, you can use these commands:

| Command | Shortcut | Description |
|---------|----------|-------------|
| `capture` | `c` | Capture full screen and get AI analysis |
| `region` | `r` | Select a specific region to capture (highlight mode) |
| `window` | `w` | Select a specific window to capture |
| `query` | `q` | Capture screen with a custom question |
| `clear` | - | Clear conversation history |
| `history` | - | Show conversation message count |
| `cleanup` | - | Remove old screenshots |
| `help` | `h` | Show help message |
| `exit` | `x` | Exit the application |

### Example Workflows

**1. Quick Screen Analysis**
```
> c
```
The AI will capture your screen, extract text, and provide insights.

**2. Highlight Specific Content**
```
> r
```
You'll be prompted to click and drag to select a region. Great for focusing on specific text or UI elements.

**3. Ask Specific Questions**
```
> q
Enter your question: What is the main topic of this text?
Choose capture mode: 2 (region)
```
Select the region, and the AI will answer your specific question about the captured content.

**4. Window-Specific Capture**
```
> w
```
Click on any window to capture just that window's content.

## 🛠️ Platform-Specific Notes

### macOS
- Uses native `screencapture` command
- Supports all capture modes out of the box
- May require Screen Recording permissions (System Settings → Privacy & Security → Screen Recording)

### Linux
- Requires `scrot` or `imagemagick` installed:
  ```bash
  # Ubuntu/Debian
  sudo apt-get install scrot
  # or
  sudo apt-get install imagemagick
  
  # Fedora
  sudo dnf install scrot
  # or
  sudo dnf install ImageMagick
  ```

### Windows
- Basic functionality works, but interactive region selection is limited
- Consider using third-party screen capture tools

## 🔒 Security & Privacy

**📖 Detailed Information**: See [SECURITY.md](SECURITY.md) for comprehensive security documentation.

### What You Should Know:

**Data That Leaves Your Computer:**
- ✅ Extracted text from screenshots → Sent to AI provider
- ✅ Your typed questions → Sent to AI provider
- ✅ Conversation history → Sent to AI provider

**Data That Stays Local:**
- ✅ Screenshot images (never sent to AI)
- ✅ Stored temporarily in system temp folder
- ✅ Auto-deleted after 1 day

### Recommendations:

✅ **Safe to Use With:**
- Public websites and articles
- Educational content
- Open-source code
- Your own personal notes

❌ **Never Use With:**
- Passwords or login screens
- Banking or financial information
- Medical records (HIPAA protected)
- Confidential work documents
- Personal identifiable information
- Anything under NDA

### Best Practices:

1. **Use User Secrets for API keys** (not appsettings.json):
   ```bash
   dotnet user-secrets set "ApiSettings:ApiKey" "your-key"
   ```

2. **Review before capturing** - Think: "Would I email this to a stranger?"

3. **Use region selection** - Only capture what you need

4. **Demo mode for sensitive content** - Run without API key (no data sent)

5. **Regular cleanup** - Use the `cleanup` command

### Privacy by Design:

- ✅ No telemetry or tracking
- ✅ No persistent logs
- ✅ Conversation history cleared on exit
- ✅ Screenshots excluded from git
- ✅ API keys encrypted (when using User Secrets)

## 🎯 Use Cases

- **Learning Assistant**: Capture educational content and ask questions
- **Code Review**: Capture code snippets and get explanations
- **Documentation Helper**: Capture error messages and get solutions
- **Research Tool**: Analyze articles, papers, or web content
- **Accessibility**: Convert visual content to analyzable text
- **Meeting Notes**: Capture presentation slides and get summaries

## 🔧 Troubleshooting

### OCR Initialization Failed
- Ensure you're running on macOS (Vision framework is macOS-only)
- Make sure you have macOS 10.15 (Catalina) or later
- Swift must be available (comes with Xcode Command Line Tools)

### Screen Capture Not Working (macOS)
- Grant Screen Recording permission:
  - System Settings → Privacy & Security → Screen Recording
  - Add Terminal or your IDE to the allowed apps

### API Errors
- Verify your API key is correct
- Check your API provider's usage limits and billing
- Ensure you have internet connection

### No Text Extracted
- Ensure the captured area contains readable text
- Text should be reasonably sized and clear
- Try capturing a larger area

## 📦 Project Structure

```
botproj.1/
├── Program.cs                  # Main application entry point
├── ScreenCaptureService.cs     # Screen capture functionality
├── OcrService.cs               # OCR text extraction
├── AiChatbotService.cs         # AI API integration
├── appsettings.json            # Configuration file
├── botproj.1.csproj            # Project file
└── README.md                   # This file
```

## 🤝 Contributing

Feel free to fork this project and submit pull requests for improvements!

### Ideas for Enhancement
- Support for multiple languages in OCR
- GUI interface
- Screenshot annotation
- Export conversation history
- Custom AI prompts/personalities
- Integration with more AI providers
- Image preprocessing for better OCR

## 📄 License

This project is open source and available under the MIT License.

## 🙏 Acknowledgments

- [Apple Vision Framework](https://developer.apple.com/documentation/vision) for OCR text recognition
- [OpenAI](https://openai.com) for GPT models
- [Anthropic](https://anthropic.com) for Claude models

## 📞 Support

For issues, questions, or suggestions, please open an issue on GitHub.

---

**Happy screen reading! 🎉**

