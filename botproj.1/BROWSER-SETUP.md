# 🌐 Browser Extension Setup - NO TERMINAL NEEDED!

You wanted to use this **directly from websites** without touching the terminal. Here's how!

## 🎯 What You Get

✅ **Use on ANY webpage** - Works everywhere  
✅ **Right-click menu** - Select text → Right-click → Analyze  
✅ **Keyboard shortcuts** - `⌘⇧S` for instant analysis  
✅ **Beautiful overlay** - Results appear right on the page  
✅ **No terminal switching** - Stay in your browser  

---

## 🚀 Quick Setup (3 Steps - 5 Minutes)

### Step 1: Start the Backend (One-Time Setup)

**Option A: Double-Click Method (Easiest)**

1. Find the file: `start-web-server.sh`
2. Right-click → Open With → Terminal
3. Or run in Terminal:
   ```bash
   cd /Users/cameronhill/botproj.1
   chmod +x start-web-server.sh
   ./start-web-server.sh
   ```

**Option B: Quick Terminal Command**
```bash
cd /Users/cameronhill/botproj.1
dotnet run --urls=http://localhost:5000
```

You should see:
```
🌐 Web server starting at http://localhost:5000
🔌 Browser extension can now connect!
```

**Keep this running!** Minimize the window, don't close it.

---

### Step 2: Install Browser Extension

#### Chrome / Brave / Arc / Edge:

1. Open your browser
2. Go to: `chrome://extensions/`
3. Toggle ON: **"Developer mode"** (top-right corner)
4. Click: **"Load unpacked"**
5. Navigate to: `/Users/cameronhill/botproj.1/browser-extension/`
6. Click **"Select"**
7. Done! 🎉

You'll see a 🧩 puzzle icon appear. Click it and **pin** the AI Screen Reader extension.

#### Safari:

(Requires conversion - use Chrome/Brave for now, or I can create a Safari version)

---

### Step 3: Try It Out!

1. **Visit any webpage** (try Wikipedia, news site, anything!)
2. **Select some text**
3. **Right-click** on the selection
4. Click **"Analyze with AI 🤖"**
5. **See the magic!** ✨

A beautiful overlay appears with AI analysis!

---

## 📖 How to Use It

### Method 1: Right-Click Context Menu (Easiest)
```
1. Select text on any page
2. Right-click
3. Click "Analyze with AI 🤖"
4. See results instantly!
```

### Method 2: Keyboard Shortcut (Fastest)
```
1. Select text
2. Press ⌘⇧S (Mac) or Ctrl⇧S (Windows)
3. Instant analysis!
```

### Method 3: Extension Icon
```
1. Click 🤖 icon in toolbar
2. Choose:
   - Capture Selection
   - Capture Whole Page
   - Ask Question
```

### Method 4: Ask Questions
```
1. Select text
2. Right-click → "Ask Question about Selection"
3. Type your question
4. Get targeted answer!
```

---

## 🎬 Example Workflows

### Studying on Wikipedia
```
1. Reading about quantum physics
2. Highlight confusing paragraph
3. Press ⌘⇧S
4. Get simple explanation!
```

### Reading News
```
1. Long article about economics
2. Click extension icon
3. "Capture Visible Page"
4. Get summary!
```

### Learning a Language
```
1. Select foreign text
2. Right-click → "Ask Question"
3. Ask: "Translate and explain this"
4. Get translation + context!
```

### Research
```
1. Reading academic paper
2. Highlight complex section
3. Right-click → "Analyze with AI"
4. Get breakdown!
```

---

## ⚙️ Configuration

### Add API Key (For AI Analysis)

**Method 1: User Secrets (Secure)**
```bash
cd /Users/cameronhill/botproj.1
dotnet user-secrets set "ApiSettings:ApiKey" "your-key-here"
dotnet user-secrets set "ApiSettings:Provider" "openai"
```

**Method 2: Config File** (Less secure)
Edit `appsettings.json`:
```json
{
  "ApiSettings": {
    "Provider": "openai",
    "ApiKey": "your-actual-key",
    "Model": "gpt-4o"
  }
}
```

### Without API Key?
No problem! Demo mode still works:
- ✅ Shows extracted text
- ✅ Word/character counts
- ✅ All browser features
- ❌ No AI analysis (just displays text)

---

## 🔧 Troubleshooting

### "Server not running" error in extension

**Fix**: Start the backend server
```bash
cd /Users/cameronhill/botproj.1
dotnet run --urls=http://localhost:5000
```

### Extension icon not showing

**Fix**: 
1. Go to `chrome://extensions/`
2. Make sure it's enabled
3. Click puzzle piece 🧩 → Pin the extension

### Nothing happens when clicking

**Fix**:
1. Open browser console (F12)
2. Check for errors
3. Make sure server is running
4. Visit http://localhost:5000/api/health to test

### "CORS" error

**Fix**: Restart the server - CORS is configured automatically

---

## 🎯 What's Different from Terminal Version?

| Feature | Browser Extension | Terminal Version |
|---------|------------------|------------------|
| **Use from websites** | ✅ YES | ❌ No |
| **No terminal needed** | ✅ YES | ❌ Must use terminal |
| **Right-click menu** | ✅ YES | ❌ No |
| **Keyboard shortcuts** | ✅ YES | ❌ No |
| **Screen OCR** | ❌ No (text only) | ✅ YES |
| **Image capture** | ❌ No | ✅ YES |
| **Ease of use** | ⭐⭐⭐⭐⭐ | ⭐⭐⭐ |

**Browser Extension**: Best for analyzing text on websites  
**Terminal Version**: Best for capturing anything on screen (images, PDFs, etc.)

---

## 🚀 Auto-Start Server (Advanced)

### Make server start automatically:

**Option 1: Login Item (macOS)**
1. System Settings → General → Login Items
2. Click "+" → Add `start-web-server.sh`
3. Server starts when you log in!

**Option 2: LaunchAgent (macOS)**
Create file: `~/Library/LaunchAgents/com.screenreader.server.plist`
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
    <key>Label</key>
    <string>com.screenreader.server</string>
    <key>ProgramArguments</key>
    <array>
        <string>/usr/local/share/dotnet/dotnet</string>
        <string>run</string>
        <string>--urls=http://localhost:5000</string>
    </array>
    <key>WorkingDirectory</key>
    <string>/Users/cameronhill/botproj.1</string>
    <key>RunAtLoad</key>
    <true/>
    <key>KeepAlive</key>
    <true/>
</dict>
</plist>
```

Then:
```bash
launchctl load ~/Library/LaunchAgents/com.screenreader.server.plist
```

---

## 📝 Summary

### To Start Using:

1. **Start server once**: `./start-web-server.sh`
2. **Install extension once**: Load unpacked from `browser-extension/`
3. **Use anywhere**: Select text → Right-click → Analyze!

### Daily Use:

1. Server runs in background (minimize terminal)
2. Browse normally
3. Analyze any text instantly with right-click or `⌘⇧S`
4. No terminal interaction needed!

---

## 🎉 You're Done!

Now you can:
- ✅ Analyze text on ANY website
- ✅ No terminal switching required
- ✅ Right-click or keyboard shortcut
- ✅ Beautiful in-page results

**Try it now**: Visit any webpage, select text, right-click! 🚀

---

## 💡 Pro Tips

1. **Pin the extension** for easy access
2. **Learn `⌘⇧S` shortcut** - super fast!
3. **Use "Ask Question"** for specific queries
4. **Try "Capture Page"** for article summaries
5. **Keep server running** in the background

Enjoy your AI-powered browsing! 🎊





