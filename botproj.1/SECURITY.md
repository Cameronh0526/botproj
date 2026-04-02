# Security and privacy

How the AI Screen Reader handles data and third-party services.

## Data flow

```
Your screen → Screenshot (temp file) → OCR text → AI API → Response
                    ↓
         Local temp storage (~1 day) → Auto-deleted
```

## What leaves your machine

**Sent to OpenAI / Anthropic**

- Text from OCR (CLI) or text you select in the browser
- Questions you type
- Conversation history for the current session

**Not sent**

- Raw screenshot images (CLI path: local only)
- Device metadata or location
- File paths (only text content is transmitted)

## Local storage

- **Temp screenshots (macOS):** e.g. under `~/Library/Caches/TemporaryItems/ScreenReaderBot/` as PNGs; not encrypted; auto-deleted after about one day; `cleanup` clears old files.
- **Conversation:** In memory; cleared when the app exits. No persistent chat logs in the default design.

## API keys

- **Preferred:** `dotnet user-secrets set "ApiSettings:ApiKey" "..."` — stored outside the repo.
- **appsettings.json:** Convenient; keep out of git; plain text on disk.
- **Environment:** `ApiSettings__ApiKey` — good for servers; session may end when the shell closes.

## Third-party policies

- **OpenAI:** https://openai.com/policies/privacy-policy  
- **Anthropic:** https://www.anthropic.com/legal/privacy  

Retention and training rules are governed by each provider and your account settings.

## Risks

**High**

- Capturing banking, passwords, NDAs, or PHI sends that text to the AI provider. Do not capture sensitive screens.

**Medium**

- Temp files exist briefly on disk; other privileged local processes could read them.
- API key in `appsettings.json` is readable on the filesystem.

**Lower**

- Traffic to APIs uses HTTPS.

## Practices

**Do:** User Secrets for keys; capture only what you need; use region mode when possible; demo mode (no key) when you must not call an API; keep OS updated.

**Don't:** Capture credentials or regulated data; commit real keys; assume enterprise compliance without review.

## Compliance note

Not HIPAA- or SOC2-certified. EU users: data may go to US-based AI providers—assess GDPR obligations. For work use, follow employer policy.

## If you captured something sensitive

1. Quit the app (clears in-memory history).  
2. Delete temp screenshots: `rm -rf ~/Library/Caches/TemporaryItems/ScreenReaderBot/`  
3. Rotate any exposed secrets.  
4. Contact the AI provider about deletion if required.

## Disclaimer

Use at your own risk. You are responsible for applicable laws, provider terms, and not processing restricted data.

**When in doubt, do not capture it.**

---

Last updated: October 2025
