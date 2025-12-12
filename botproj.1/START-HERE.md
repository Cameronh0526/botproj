# 🚀 START HERE - AI Screen Reader

## Choose Your Mode

### 🌐 Browser Mode (RECOMMENDED - No Terminal Needed!)
**Use from ANY website** - Select text → Right-click → AI analysis!

#### Quick Start:
```bash
cd /Users/cameronhill/botproj.1
./start-web-server.sh
```

Then follow: **[BROWSER-SETUP.md](BROWSER-SETUP.md)** ← Click this!

---

### 💻 Terminal Mode (For Screen Capture with OCR)
**Capture entire screen, windows, or regions** - Full OCR capabilities

#### Quick Start:
```bash
cd /Users/cameronhill/botproj.1
dotnet run
```

Type `r` to select a region, `c` for full screen.

See: **[QUICKSTART.md](QUICKSTART.md)**

---

## What's The Difference?

| Feature | 🌐 Browser Mode | 💻 Terminal Mode |
|---------|----------------|------------------|
| **Use from websites** | ✅ YES | ❌ No |
| **No terminal needed** | ✅ YES | ❌ No |
| **Right-click menu** | ✅ YES | ❌ No |
| **Keyboard shortcuts** | ⌘⇧S | Must type commands |
| **Screen OCR** | ❌ Text only | ✅ Full OCR |
| **Image capture** | ❌ No | ✅ YES |
| **Setup** | Install extension once | Run each time |
| **Best for** | Web browsing, studying | Screenshots, any app |

---

## 🎯 I Recommend: Browser Mode!

Since you wanted to **use it from websites without going to terminal**, here's what to do:

### Step 1: Start Server (One Time)
```bash
cd /Users/cameronhill/botproj.1
chmod +x start-web-server.sh
./start-web-server.sh
```

**Keep it running!** (Minimize the window)

### Step 2: Install Extension (One Time)
1. Open Chrome/Brave
2. Go to `chrome://extensions/`
3. Enable "Developer mode" (top-right)
4. Click "Load unpacked"
5. Select folder: `/Users/cameronhill/botproj.1/browser-extension/`

### Step 3: Use It!
1. Visit any webpage
2. Select text
3. Right-click → "Analyze with AI 🤖"
4. Done! ✨

**Full instructions**: [BROWSER-SETUP.md](BROWSER-SETUP.md)

---

## 🔑 API Key Setup (Optional)

Works without API key in demo mode! But for AI analysis:

```bash
# OpenAI
dotnet user-secrets set "ApiSettings:Provider" "openai"
dotnet user-secrets set "ApiSettings:ApiKey" "sk-proj-YOUR-KEY"

# OR Anthropic Claude
dotnet user-secrets set "ApiSettings:Provider" "anthropic"
dotnet user-secrets set "ApiSettings:ApiKey" "sk-ant-YOUR-KEY"
```

Get keys:
- OpenAI: https://platform.openai.com/api-keys
- Anthropic: https://console.anthropic.com/

---

## 📚 All Documentation

- **[START-HERE.md](START-HERE.md)** ← You are here
- **[BROWSER-SETUP.md](BROWSER-SETUP.md)** - Browser extension setup (RECOMMENDED)
- **[QUICKSTART.md](QUICKSTART.md)** - Terminal mode quick start
- **[README.md](README.md)** - Complete documentation
- **[AI-MODELS-GUIDE.md](AI-MODELS-GUIDE.md)** - Model options and configuration
- **[SECURITY.md](SECURITY.md)** - Security and privacy details
- **[browser-extension/README.md](browser-extension/README.md)** - Extension docs

---

## ✨ Quick Commands Reference

### Browser Mode:
- **Right-click** on selected text → "Analyze with AI"
- **⌘⇧S** (or Ctrl⇧S) - Analyze selection
- **Click extension icon** → Options

### Terminal Mode:
- **`r`** - Select region
- **`c`** - Full screen capture
- **`w`** - Window capture  
- **`q`** - Ask question
- **`help`** - Show all commands

---

## 🎉 You're Ready!

**For web browsing** (recommended):
```bash
./start-web-server.sh
```
Then install extension and use from any website!

**For screen capture**:
```bash
dotnet run
```
Then type commands in terminal.

---

## 💡 Need Help?

1. **Browser extension not working?** → Check [BROWSER-SETUP.md](BROWSER-SETUP.md)
2. **OCR issues?** → Check [QUICKSTART.md](QUICKSTART.md)
3. **Want different AI model?** → Check [AI-MODELS-GUIDE.md](AI-MODELS-GUIDE.md)
4. **Security questions?** → Check [SECURITY.md](SECURITY.md)

---

**Have fun! 🚀**





