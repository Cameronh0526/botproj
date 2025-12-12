# 🤖 AI Models Guide

## Current Configuration

Your app now uses the **latest available models** as of October 2024!

### What Was Updated:

✅ **OpenAI**: Upgraded to `gpt-4o` (full model)  
✅ **Anthropic**: Using `claude-3-5-sonnet-20241022` (latest)  
✅ **Token limits**: Increased to 2000 for better responses  
✅ **Configurable**: You can now choose any model!  

---

## 📊 Available Models

### OpenAI Models

| Model | Description | Speed | Cost | Best For |
|-------|-------------|-------|------|----------|
| **gpt-4o** | Most capable GPT-4 variant | Medium | $$$ | Complex analysis, detailed responses |
| **gpt-4o-mini** | Fast & affordable | Fast | $ | Quick responses, cost-effective |
| **o1-mini** | Advanced reasoning | Slow | $$$ | Logic puzzles, math, code |
| **o1-preview** | Cutting-edge reasoning | Very Slow | $$$$ | Research-level analysis |

**Default**: `gpt-4o` (best balance)

---

### Anthropic Claude Models

| Model | Date | Description | Speed | Cost |
|-------|------|-------------|-------|------|
| **claude-3-5-sonnet-20241022** | Oct 2024 | **Latest & Greatest** | Fast | $$ |
| **claude-3-opus-20240229** | Feb 2024 | Most capable | Medium | $$$ |
| **claude-3-sonnet-20240229** | Feb 2024 | Balanced | Fast | $$ |
| **claude-3-haiku-20240307** | Mar 2024 | Fastest | Very Fast | $ |

**Default**: `claude-3-5-sonnet-20241022` (recommended)

---

## ⚙️ How to Choose a Model

### Option 1: Automatic (Recommended)

Leave it as `"auto"` in appsettings.json:
```json
{
  "ApiSettings": {
    "Model": "auto"
  }
}
```

This uses:
- `gpt-4o` for OpenAI
- `claude-3-5-sonnet-20241022` for Anthropic

### Option 2: Specify a Model

Edit `appsettings.json`:
```json
{
  "ApiSettings": {
    "Provider": "openai",
    "ApiKey": "your-key",
    "Model": "gpt-4o-mini"
  }
}
```

### Option 3: Use User Secrets (More Secure)

```bash
# Set provider and key
dotnet user-secrets set "ApiSettings:Provider" "openai"
dotnet user-secrets set "ApiSettings:ApiKey" "your-key"

# Set specific model (optional)
dotnet user-secrets set "ApiSettings:Model" "gpt-4o-mini"
```

---

## 💡 Recommendations by Use Case

### 📚 **Learning & Education**
- **OpenAI**: `gpt-4o-mini` (fast, affordable)
- **Anthropic**: `claude-3-haiku-20240307` (quick responses)

### 💼 **Professional Work**
- **OpenAI**: `gpt-4o` (best quality)
- **Anthropic**: `claude-3-5-sonnet-20241022` (latest, balanced)

### 🧮 **Complex Analysis**
- **OpenAI**: `o1-mini` (advanced reasoning)
- **Anthropic**: `claude-3-opus-20240229` (most capable)

### 💰 **Budget-Conscious**
- **OpenAI**: `gpt-4o-mini`
- **Anthropic**: `claude-3-haiku-20240307`

### 🚀 **Speed Priority**
- **OpenAI**: `gpt-4o-mini`
- **Anthropic**: `claude-3-haiku-20240307`

---

## 📈 Performance Comparison

### Response Quality (1-10)
- `gpt-4o`: 9/10
- `gpt-4o-mini`: 7/10
- `claude-3-5-sonnet-20241022`: 9/10
- `claude-3-opus-20240229`: 10/10
- `claude-3-haiku-20240307`: 6/10

### Speed (requests/minute)
- `gpt-4o`: ~20
- `gpt-4o-mini`: ~60
- `claude-3-5-sonnet-20241022`: ~50
- `claude-3-haiku-20240307`: ~100

### Cost (per 1M tokens)
- `gpt-4o`: ~$15
- `gpt-4o-mini`: ~$0.60
- `claude-3-5-sonnet-20241022`: ~$15
- `claude-3-opus-20240229`: ~$75
- `claude-3-haiku-20240307`: ~$1

---

## 🔧 Testing Different Models

Want to try them all? Create a test script:

```bash
# Test gpt-4o-mini (fast & cheap)
dotnet user-secrets set "ApiSettings:Model" "gpt-4o-mini"
dotnet run

# Test full gpt-4o
dotnet user-secrets set "ApiSettings:Model" "gpt-4o"
dotnet run

# Test Claude 3.5 Sonnet
dotnet user-secrets set "ApiSettings:Provider" "anthropic"
dotnet user-secrets set "ApiSettings:Model" "claude-3-5-sonnet-20241022"
dotnet run
```

---

## ❓ FAQ

### Q: What's the "2023-06-01" I saw?
A: That's the Anthropic **API version**, not the model version. It's the protocol version, similar to HTTP/1.1 vs HTTP/2.

### Q: Which model is best?
A: For your screen reader app:
- **Best balance**: `gpt-4o` or `claude-3-5-sonnet-20241022`
- **Fastest**: `gpt-4o-mini` or `claude-3-haiku-20240307`
- **Highest quality**: `o1-mini` or `claude-3-opus-20240229`

### Q: Can I use multiple models?
A: Not simultaneously, but you can switch between them by changing the config.

### Q: Are these the latest models?
A: Yes! Updated as of October 2024:
- Claude 3.5 Sonnet (20241022) - released October 2024
- GPT-4o - latest from OpenAI
- o1-mini/preview - newest reasoning models

### Q: What about GPT-4 Turbo?
A: GPT-4o is newer and better than GPT-4 Turbo. It's faster, cheaper, and more capable.

### Q: What happened to GPT-3.5?
A: It's been superseded by GPT-4o-mini, which is better in every way at a similar price point.

---

## 🎯 Quick Reference

**For your screen reading app, I recommend:**

**Default (Auto Mode)**:
- ✅ `gpt-4o` (OpenAI)
- ✅ `claude-3-5-sonnet-20241022` (Anthropic)

**If you want speed**:
```json
"Model": "gpt-4o-mini"
```

**If you want maximum quality**:
```json
"Model": "claude-3-opus-20240229"
```

**If you're on a budget**:
```json
"Model": "claude-3-haiku-20240307"
```

---

## 📅 Version History

- **October 2024**: Claude 3.5 Sonnet updated (`20241022`)
- **June 2024**: GPT-4o released
- **February 2024**: Claude 3 family released
- **2023**: Anthropic API v2023-06-01 (still current)

---

## 🚀 What's Next?

OpenAI and Anthropic regularly release new models. When they do:

1. Check the [OpenAI Platform](https://platform.openai.com/docs/models) or [Anthropic Docs](https://docs.anthropic.com/claude/docs/models-overview)
2. Update the model name in `appsettings.json`
3. No code changes needed!

---

**Bottom Line**: You're now using the **latest and greatest** AI models available! 🎉





