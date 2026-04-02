# AI Screen Reader Chatbot

Screen capture, OCR (Apple Vision on macOS), and AI-powered analysis via OpenAI or Anthropic. Optional CLI, local web API, and Chrome-style browser extension.

## Security and privacy

This app sends extracted text to third-party AI services. Read [SECURITY.md](SECURITY.md) before use. Do not capture passwords, banking data, or confidential content.

**Summary:** Screenshots stay local and are auto-deleted after about one day. Only text (not images) is sent to the AI provider.

## Features

- **Capture:** Full screen, region selection, or window-specific capture (CLI).
- **OCR:** Apple Vision on macOS; no extra OCR install.
- **AI:** OpenAI or Anthropic; conversation context in session; demo mode without API key.
- **Browser extension:** Analyze selected or visible page text via a local server (text only; no screen OCR in the browser).

## Prerequisites

- .NET 9 SDK or later
- **macOS** for Vision OCR (CLI capture)
- OpenAI or Anthropic API key (optional for demo mode)

## Installation

```bash
cd /path/to/botproj.1
dotnet restore
```

Configure an API key (pick one):

- **appsettings.json** — set `ApiSettings:Provider` and `ApiSettings:ApiKey`
- **User secrets (recommended):**  
  `dotnet user-secrets init` then set `ApiSettings:ApiKey` and `ApiSettings:Provider`
- **Environment:** `ApiSettings__ApiKey`, `ApiSettings__Provider`

Providers: `openai` (e.g. GPT-4o-mini) or `anthropic` (e.g. Claude 3.5 Sonnet), per `appsettings.json` / defaults in code.

## Run (CLI / screen OCR)

```bash
dotnet run
```

Grant Screen Recording if prompted (System Settings → Privacy & Security → Screen Recording).

### Commands

| Command | Shortcut | Description |
|---------|----------|-------------|
| capture | c | Full screen + AI |
| region | r | Select region + AI |
| window | w | Pick window + AI |
| query | q | Custom question + capture |
| clear | | Clear conversation |
| history | | Message count |
| cleanup | | Remove old screenshots |
| help | h | Help |
| exit | x | Quit |

## Run (web API + browser extension)

Start the local API (listens on `http://localhost:5000`):

```bash
dotnet run -- --web
```

Or use `./start-web-server.sh` from the project root.

**Chrome / Brave / Edge:** Extensions → Developer mode → Load unpacked → choose the `browser-extension` folder. Ensure the server is running on port 5000.

Use the toolbar popup, context menu **Analyze with AI**, or the configured keyboard shortcut to send selected text to `http://localhost:5000/api/analyze`.

**Safari:** Use Apple's Safari Web Extension workflow (e.g. convert with Xcode) or the helper script `build-safari-extension.sh`; source files are under `safari-extension-source/`.

## Security

See [SECURITY.md](SECURITY.md) for data flow, API key handling, and what is sent to third parties.

## Troubleshooting

- **OCR / Vision:** macOS only; Xcode Command Line Tools / Swift as needed.
- **Capture:** Screen Recording permission for Terminal or your IDE.
- **API errors:** Check key, billing, and network.
- **Extension:** Confirm the .NET server is listening on `http://localhost:5000`.

## Project layout

```
botproj.1/
├── Program.cs              # CLI entry
├── ProgramWeb.cs           # Web server entry
├── WebServer.cs            # HTTP API
├── ScreenCaptureService.cs
├── OcrService.cs
├── AiChatbotService.cs
├── browser-extension/      # Chromium MV3 extension
├── safari-extension-source/
├── appsettings.json
└── botproj.1.csproj
```

## License

MIT License.
