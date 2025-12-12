# 🌐 Browser Extension - AI Screen Reader

Use AI Screen Reader **directly from your browser** - no terminal needed!

## ✨ Features

- 🖱️ **Right-click context menu** - Select text → Right-click → "Analyze with AI"
- ⌨️ **Keyboard shortcuts** - `⌘⇧S` to analyze selection
- 🎯 **Browser toolbar** - Click extension icon for options
- 📄 **Whole page analysis** - Analyze entire page content
- 💬 **Ask questions** - Ask specific questions about selected text
- 🎨 **Beautiful overlay** - Results appear on the page itself

## 🚀 Installation

### Step 1: Start the Backend Server

```bash
cd /Users/cameronhill/botproj.1
dotnet run --project ProgramWeb.cs --urls=http://localhost:5000
```

Or create a launch script:
```bash
# Save as start-server.command
#!/bin/bash
cd /Users/cameronhill/botproj.1
dotnet run --urls=http://localhost:5000
```

Make it executable:
```bash
chmod +x start-server.command
```

Then double-click `start-server.command` to start!

### Step 2: Install Browser Extension

#### For Chrome / Brave / Edge:

1. Open browser and go to: `chrome://extensions/`
2. Enable "Developer mode" (toggle in top-right)
3. Click "Load unpacked"
4. Select folder: `/Users/cameronhill/botproj.1/browser-extension/`
5. Done! You'll see the 🤖 icon in your toolbar

#### For Safari:

1. Safari → Settings → Advanced → Show Develop menu
2. Develop → Allow Unsigned Extensions
3. Safari → Settings → Extensions
4. Enable the extension

(Note: Safari requires converting to Safari extension format - use Chrome for now)

### Step 3: Add Icons (Optional)

Create simple icon files in `browser-extension/icons/`:
- `icon16.png` (16x16)
- `icon48.png` (48x48)
- `icon128.png` (128x128)

Or use emoji placeholders - they work fine!

## 📖 How to Use

### Method 1: Right-Click Menu

1. Visit any webpage
2. **Select some text**
3. **Right-click** on the selection
4. Click **"Analyze with AI 🤖"**
5. See beautiful overlay with AI analysis!

### Method 2: Keyboard Shortcut

1. Select text on any page
2. Press **`⌘⇧S`** (Mac) or **`Ctrl⇧S`** (Windows/Linux)
3. Instant AI analysis!

### Method 3: Extension Popup

1. Click the **🤖 icon** in your toolbar
2. Choose an option:
   - **Capture Selection** - Analyze selected text
   - **Capture Visible Page** - Analyze whole page
   - **Ask Question** - Ask about selected text
   - **Settings** - Configure the extension

### Method 4: Analyze Whole Page

1. Click extension icon
2. Click "Capture Visible Page"
3. Get summary of entire page!

## ⌨️ Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `⌘⇧S` or `Ctrl⇧S` | Analyze selected text |
| `⌘⇧V` or `Ctrl⇧V` | Analyze visible page |
| `Esc` | Close results overlay |

## 🎯 Use Cases

- 📚 **Studying** - Highlight confusing text, get instant explanations
- 🌍 **Foreign languages** - Translate and explain text
- 📰 **Research** - Summarize articles
- 💼 **Work** - Analyze emails, documents, reports
- 🤔 **Learning** - Ask questions about anything you're reading

## 🔧 Troubleshooting

### "Server not running" error

**Solution**: Make sure the backend is running:
```bash
cd /Users/cameronhill/botproj.1
dotnet run --urls=http://localhost:5000
```

### Extension icon not showing

**Solution**: 
1. Go to `chrome://extensions/`
2. Make sure extension is enabled
3. Pin it: Click puzzle piece icon → Pin AI Screen Reader

### "No response" when analyzing

**Solution**:
1. Check browser console (F12) for errors
2. Make sure server shows: `🌐 Web server starting at http://localhost:5000`
3. Try visiting: http://localhost:5000/api/health

### CORS errors

The server is configured to allow requests from the extension. If you see CORS errors:
1. Restart the server
2. Make sure you're using `http://localhost:5000` not `https://`

## 🔐 Privacy & Security

✅ **Your data stays local** - Everything runs on YOUR computer  
✅ **No external tracking** - Extension doesn't send data anywhere except your local server  
✅ **Only text sent to AI** - No screenshots, only the text you select  
✅ **You control everything** - You can see exactly what's being sent  

### What Gets Sent Where:

1. **Browser → Local Server** (`localhost:5000`): Selected text
2. **Local Server → AI Provider**: Text (if API key configured)
3. **AI Provider → You**: Response

No data goes anywhere else!

## 💡 Tips & Tricks

### Tip 1: Keep Server Running
Create a startup script to automatically run the server when you log in.

### Tip 2: Use Shortcuts
Learn the keyboard shortcuts - much faster than right-clicking!

### Tip 3: Whole Page Summaries
Use "Capture Visible Page" to get quick summaries of long articles.

### Tip 4: Ask Specific Questions
Select text → "Ask Question" → Get targeted answers.

### Tip 5: Demo Mode
Works without API key! Try it first before setting up AI.

## 🆕 What's Different from Terminal Version?

| Feature | Browser Extension | Terminal Version |
|---------|------------------|------------------|
| **Where you use it** | Any webpage | Terminal only |
| **How to trigger** | Right-click or shortcut | Type commands |
| **Screen capture** | No (text only) | Yes (full OCR) |
| **Ease of use** | ⭐⭐⭐⭐⭐ | ⭐⭐⭐ |
| **Setup** | One-time install | Run every time |

## 🔄 Updates

To update the extension after changes:
1. Go to `chrome://extensions/`
2. Click refresh icon on the extension
3. Reload any open tabs

## 📦 Files Structure

```
browser-extension/
├── manifest.json          # Extension configuration
├── popup.html            # Extension popup UI
├── popup.js              # Popup logic
├── content.js            # Page content interaction
├── content.css           # Overlay styles
├── background.js         # Background service worker
├── icons/                # Extension icons
└── README.md            # This file
```

## 🎉 You're All Set!

1. ✅ Server running at http://localhost:5000
2. ✅ Extension installed in browser
3. ✅ Ready to analyze text on any page!

**Try it now**: Visit any website, select some text, right-click, and choose "Analyze with AI"! 🚀





