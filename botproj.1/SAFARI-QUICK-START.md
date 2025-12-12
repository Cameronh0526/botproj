# 🚀 Safari Extension - Quick Start

## The EASIEST Way (5 Minutes, No Xcode!)

### Step 1: Enable Developer Mode in Safari

1. Open **Safari**
2. **Safari** → **Settings** (or Preferences)
3. Click **Advanced** tab
4. Check ✅ **"Show features for web developers"** (or "Show Develop menu in menu bar")

### Step 2: Allow Unsigned Extensions

1. **Safari** → **Develop** → **Allow Unsigned Extensions**
   (You'll need to do this each time Safari restarts - it's a security feature)

### Step 3: Start the Backend Server

```bash
cd /Users/cameronhill/botproj.1
./start-web-server.sh
```

**Keep this running!** Minimize the window.

### Step 4: Load the Extension

1. **Safari** → **Develop** → **Web Extension Converter...**
2. Click **"Choose Extension Folder..."**
3. Navigate to: `/Users/cameronhill/botproj.1/safari-extension-source`
4. Click **"Select"**
5. Click **"Run"** button

A new "AI Screen Reader" app window appears!

### Step 5: Enable in Safari

The extension is now loaded! To use it:

1. Click the **🧩 puzzle piece icon** in Safari toolbar
2. Find **"AI Screen Reader"**
3. Click it to enable

Or:

1. **Safari** → **Settings** → **Extensions**
2. Enable **"AI Screen Reader"**
3. Set to **"Allow on Every Website"**

### Step 6: Try It!

1. **Visit any webpage** (try Wikipedia!)
2. **Select some text**
3. **Right-click** → **"Analyze with AI"**
4. See the magic! ✨

---

## 🎯 Using It

### Right-Click Menu
- Select text → Right-click → "Analyze with AI"

### Keyboard Shortcut
- Select text → Press **⌘⇧S**

### Toolbar Icon
- Click 🤖 icon → Choose action

---

## ⚠️ Important Notes

### Must Enable Each Time
Safari **disables unsigned extensions** when it restarts for security. Each time you open Safari:
1. Safari → Develop → Allow Unsigned Extensions

### Keep Server Running
The extension needs the backend:
```bash
./start-web-server.sh
```

### Keep Extension App Open
Don't quit the "AI Screen Reader" app window that appeared - minimize it!

---

## 🔧 Troubleshooting

### "Develop menu not showing"
- Safari → Settings → Advanced → Enable "Show features for web developers"

### "Extension doesn't work"
1. Check: Safari → Develop → Allow Unsigned Extensions (enabled?)
2. Check: Backend server running? (http://localhost:5000)
3. Check: Safari → Settings → Extensions → AI Screen Reader (enabled?)

### "Can't load extension"
- Make sure you selected the `safari-extension-source` folder, not `browser-extension`

### "Extension disabled after Safari restart"
- Normal! Safari → Develop → Allow Unsigned Extensions (do this each time)

---

## 💡 Want a Permanent Solution?

### Option A: Build Properly with Xcode

```bash
cd /Users/cameronhill/botproj.1
./build-safari-extension.sh
```

This creates a proper Safari extension that doesn't get disabled.

**Requirements**: Xcode (free from App Store)

### Option B: Use Chrome/Brave Instead

The Chrome extension works great on Mac:
- ✅ Easier setup
- ✅ Doesn't get disabled
- ✅ No Xcode needed

See: [BROWSER-SETUP.md](BROWSER-SETUP.md)

---

## 📊 Quick Comparison

| Method | Setup Time | Gets Disabled? | Xcode Needed? |
|--------|-----------|----------------|---------------|
| **Developer Mode** | 5 min | Yes (each restart) | ❌ No |
| **Xcode Build** | 15 min | ❌ No | ✅ Yes |
| **Chrome Extension** | 2 min | ❌ No | ❌ No |

---

## 🎉 You're Done!

Now you can:
- ✅ Analyze text on any website
- ✅ Right-click or use ⌘⇧S
- ✅ Get AI insights instantly

**Remember**: After Safari restarts, re-enable: Safari → Develop → Allow Unsigned Extensions

Enjoy! 🚀





