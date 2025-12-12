# 🔒 Security & Privacy Guide

## Overview

This document outlines the security and privacy considerations when using the AI Screen Reader Chatbot.

## Data Flow

```
Your Screen → Screenshot (temp file) → OCR Text Extraction → AI API → Response
     ↓
Local Temp Storage (1 day) → Auto-deleted
```

## What Data Leaves Your Computer?

### Sent to AI Providers (OpenAI/Anthropic):
- ✅ **Text extracted from your screenshots** - The OCR text is sent to generate AI responses
- ✅ **Your custom questions** - Any queries you type
- ✅ **Conversation history** - Previous messages in the current session

### NOT Sent:
- ❌ **Raw screenshot images** - Images stay on your local machine only
- ❌ **Metadata** - No device info, location, or system details
- ❌ **File paths** - Only the text content is transmitted

## Local Storage

### Temporary Files
- **Location**: `~/Library/Caches/TemporaryItems/ScreenReaderBot/` (macOS)
- **Type**: PNG screenshots
- **Encryption**: Not encrypted (standard temp files)
- **Retention**: Auto-deleted after 1 day
- **Manual Cleanup**: Use `cleanup` command anytime

### No Persistent Storage
- ✅ Conversation history exists only in memory
- ✅ Cleared completely when you exit the app
- ✅ No logs written to disk
- ✅ No text content saved anywhere

## API Key Security

### ✅ Best Practice: User Secrets (Recommended)
```bash
dotnet user-secrets set "ApiSettings:ApiKey" "your-key"
```
- Stored encrypted outside project directory
- Never committed to version control
- Separate from application code

### ⚠️ Alternative: appsettings.json
- Convenient but less secure
- File is in `.gitignore` (not committed)
- Still visible as plain text on your filesystem

### ✅ Alternative: Environment Variables
```bash
export ApiSettings__ApiKey="your-key"
```
- Secure for temporary use
- Good for server deployments
- Not persisted after terminal closes

## Third-Party Services

### OpenAI
- **What they receive**: Text extracted from your screen, your questions
- **Privacy Policy**: https://openai.com/policies/privacy-policy
- **Data retention**: Subject to their policies
- **Use**: Training models (can be opted out via API settings)

### Anthropic
- **What they receive**: Text extracted from your screen, your questions
- **Privacy Policy**: https://www.anthropic.com/legal/privacy
- **Data retention**: Subject to their policies
- **Use**: Generally not used for training

## Risks to Consider

### 🔴 High Risk Scenarios
1. **Capturing sensitive information**
   - Banking details, passwords, personal documents
   - This data will be sent to AI providers
   - **Recommendation**: Don't capture sensitive screens

2. **Proprietary/confidential content**
   - Work documents under NDA, trade secrets
   - Legal agreements, unreleased information
   - **Recommendation**: Use only on public/non-sensitive content

3. **Personal identifiable information (PII)**
   - Names, addresses, ID numbers, health records
   - **Recommendation**: Avoid capturing PII

### 🟡 Medium Risk
1. **Temporary screenshot exposure**
   - Files briefly exist in temp folder
   - Could be accessed by other apps/users with permissions
   - **Mitigation**: Auto-cleanup, user permissions

2. **API key exposure**
   - If using appsettings.json, key is in plain text
   - **Mitigation**: Use User Secrets instead

### 🟢 Low Risk
1. **Network interception**
   - HTTPS encryption protects data in transit
   - Modern TLS standards

2. **Memory dumping**
   - Text exists briefly in RAM
   - Requires local system access
   - Cleared on app exit

## Security Best Practices

### ✅ DO:
- ✓ Use User Secrets for API keys
- ✓ Grant Screen Recording permission only to trusted apps
- ✓ Review what's on screen before capturing
- ✓ Run `cleanup` command regularly
- ✓ Use demo mode (no API) for highly sensitive content
- ✓ Keep your operating system updated
- ✓ Use the `region` command to capture only what you need

### ❌ DON'T:
- ✗ Capture screens with passwords, credit cards, or sensitive data
- ✗ Store API keys in appsettings.json for shared/public projects
- ✗ Run on untrusted networks without VPN
- ✗ Capture confidential work documents
- ✗ Share screenshots folder with others
- ✗ Leave the app running unattended

## Compliance Considerations

### GDPR (European Users)
- You are the data controller when using this app
- Screen content sent to US-based services (OpenAI/Anthropic)
- May not be suitable for processing EU citizen data

### HIPAA (Healthcare)
- NOT HIPAA compliant
- Do not use with protected health information (PHI)

### SOC 2 / Enterprise
- Not audited for enterprise compliance
- Evaluate against your organization's policies

## Enhanced Security Options

### Want More Privacy?

1. **Local-only OCR Mode**
   - Text extraction happens locally (already implemented)
   - Skip AI analysis for sensitive content
   - Use demo mode (no API key)

2. **Self-hosted AI**
   - Could modify to use local LLMs (Llama, GPT4All)
   - All processing stays on your machine
   - Requires additional setup

3. **Immediate Cleanup**
   - Modify auto-cleanup to delete immediately after processing
   - No persistent screenshot storage

4. **Encryption**
   - Could add screenshot encryption at rest
   - Requires additional implementation

## Audit Trail

The application currently:
- ❌ Does NOT log your activities
- ❌ Does NOT track usage
- ❌ Does NOT send telemetry
- ✅ Operates completely transparently

## Incident Response

### If You Accidentally Captured Sensitive Data:

1. **Immediately close the app** (conversation history is deleted)
2. **Clear temp folder**:
   ```bash
   rm -rf ~/Library/Caches/TemporaryItems/ScreenReaderBot/
   ```
3. **Rotate exposed credentials** (passwords, API keys, etc.)
4. **Contact AI provider** to request data deletion if needed
   - OpenAI: https://help.openai.com/
   - Anthropic: support@anthropic.com

## Regular Security Checklist

- [ ] Using User Secrets for API keys
- [ ] Screen Recording permission granted only to necessary apps
- [ ] Review macOS Security & Privacy settings
- [ ] Temp folder cleaned regularly
- [ ] Only capturing non-sensitive content
- [ ] API keys not committed to git
- [ ] Understanding what data is sent to AI providers

## Questions?

**Q: Can I use this offline?**  
A: OCR works offline. AI responses require internet connection (or demo mode).

**Q: Are screenshots end-to-end encrypted?**  
A: No, they're local temp files. Text sent to AI is encrypted in transit (HTTPS).

**Q: Can I delete my data from OpenAI/Anthropic?**  
A: Contact their support. Subject to their policies.

**Q: Is this safe for work?**  
A: Depends on your organization's policies. Check with IT/Security team.

**Q: Who can see my screenshots?**  
A: Only local users with system access. Not shared unless you explicitly send them.

## Disclaimer

This tool is provided as-is for personal use. Users are responsible for:
- Complying with applicable laws and regulations
- Understanding risks of sending data to third parties
- Not capturing or processing protected/sensitive information
- Reviewing and accepting AI provider terms of service

**When in doubt, don't capture it.**

---

*Last Updated: October 2025*

