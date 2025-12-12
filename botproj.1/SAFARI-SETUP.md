# 🧭 Safari Extension Setup - AI Screen Reader

Safari extensions require Xcode, but it's easy! Follow this guide.

## 🚀 Quick Setup (10 minutes)

### Prerequisites

✅ macOS 11 (Big Sur) or later  
✅ Safari 14 or later  
✅ Xcode (free from App Store)  

---

## Method 1: Using Xcode (Recommended)

### Step 1: Install Xcode (If Not Already Installed)

1. Open **App Store**
2. Search for **"Xcode"**
3. Click **"Get"** (it's free, but ~12GB download)
4. Wait for installation (15-30 minutes)
5. Open Xcode once to agree to license

### Step 2: Convert Extension to Safari

```bash
cd /Users/cameronhill/botproj.1

# Use Apple's converter tool
xcrun safari-web-extension-converter \
  safari-extension-source \
  --project-location . \
  --app-name "AI Screen Reader" \
  --bundle-identifier "com.screenreader.safari" \
  --swift \
  --force
```

This creates an Xcode project!

### Step 3: Build in Xcode

1. Open **"AI Screen Reader.xcodeproj"** (created above)
2. In Xcode, click the **Play button** (▶️) or press ⌘R
3. The app will open
4. Click **"Quit and Open Safari Settings"**

### Step 4: Enable in Safari

1. Safari → Settings → Extensions
2. Check ✅ **"AI Screen Reader Extension"**
3. Click **"Always Allow on Every Website"**
4. Done! 🎉

---

## Method 2: Manual Setup (If Xcode Issues)

### Step 1: Create App Bundle Structure

```bash
cd /Users/cameronhill/botproj.1
mkdir -p "AI Screen Reader.app/Contents/MacOS"
mkdir -p "AI Screen Reader.app/Contents/Resources"
mkdir -p "AI Screen Reader.app/Contents/Resources/AIScreenReaderExtension.appex/Contents/Resources"
```

### Step 2: Copy Extension Files

```bash
# Copy all extension files
cp -r safari-extension-source/* "AI Screen Reader.app/Contents/Resources/AIScreenReaderExtension.appex/Contents/Resources/"
```

### Step 3: Create Info.plist Files

I'll create these for you below...

(This method is complex - **use Method 1 with Xcode instead**)

---

## Method 3: Simple Web Extension (No Xcode Needed!)

Safari 14+ supports standard web extensions! Here's the easiest way:

### Step 1: Enable Developer Mode

1. **Safari** → **Settings** → **Advanced**
2. Check ✅ **"Show Develop menu in menu bar"**

### Step 2: Allow Unsigned Extensions

1. **Safari** → **Develop** → **Allow Unsigned Extensions**

### Step 3: Load Extension

1. **Safari** → **Develop** → **Web Extension Converter...**
2. Select folder: `/Users/cameronhill/botproj.1/safari-extension-source`
3. Click **"Run"**
4. Extension appears in Safari toolbar!

### Step 4: Enable the Extension

1. Safari → Settings → Extensions
2. Enable "AI Screen Reader"
3. Grant permissions

**That's it!** 🎉

---

## 🎯 Using the Extension

Once installed, you can:

### Right-Click Context Menu
1. Visit any webpage
2. Select some text
3. Right-click → "Analyze with AI"

### Toolbar Icon
1. Click 🤖 icon in Safari toolbar
2. Choose:
   - Capture Selection
   - Capture Visible Page
   - Ask Question

### Keyboard Shortcut
- **⌘⇧S** - Analyze selected text

---

## ⚠️ Important: Start the Backend Server!

The extension needs the local server running:

```bash
cd /Users/cameronhill/botproj.1
./start-web-server.sh
```

Keep this running in the background!

---

## 🔧 Troubleshooting

### "Xcode not found"

**Solution**: Install Xcode from App Store (it's free!)

### "Extension not appearing in Safari"

**Solution**:
1. Safari → Settings → Extensions
2. Make sure it's enabled
3. Try restarting Safari

### "Unsigned extension" error

**Solution**:
1. Safari → Develop → Allow Unsigned Extensions
2. Enable Developer mode in Safari → Settings → Advanced

### "Can't connect to server"

**Solution**: Make sure backend is running:
```bash
./start-web-server.sh
```

### Extension keeps getting disabled

**Solution**: 
1. Keep the app running (don't quit "AI Screen Reader.app")
2. Or use "Allow Unsigned Extensions" for development

---

## 🆚 Safari vs Chrome Extension

| Feature | Safari | Chrome |
|---------|--------|--------|
| **Installation** | Needs Xcode or Developer mode | Simple "Load unpacked" |
| **Performance** | Faster (native) | Good |
| **Integration** | Better with macOS | Standard |
| **Setup** | 10 min (first time) | 2 min |
| **Auto-updates** | Via App Store | Manual |

---

## 📋 Full Xcode Method (Detailed)

### 1. Install Xcode Command Line Tools

```bash
xcode-select --install
```

### 2. Install Full Xcode

From App Store (required for safari-web-extension-converter)

### 3. Convert Extension

```bash
cd /Users/cameronhill/botproj.1

xcrun safari-web-extension-converter safari-extension-source \
  --project-location . \
  --app-name "AI Screen Reader" \
  --bundle-identifier "com.screenreader.safari" \
  --swift \
  --force \
  --no-prompt
```

### 4. Open and Build

```bash
open "AI Screen Reader.xcodeproj"
```

In Xcode:
1. Select "My Mac" as target
2. Click ▶️ Run
3. App opens → Click "Quit and Open Safari Settings"

### 5. Enable in Safari

Safari → Settings → Extensions → Enable "AI Screen Reader"

---

## 🎁 Pre-Built Option

If you don't want to use Xcode, I can create a standalone installer:

1. I'll build the extension once with Xcode
2. Export as a signed app
3. You can just install and use it

(Let me know if you want this!)

---

## 💡 Quick Comparison

### Fastest Setup: Developer Mode Method (Method 3)
- ✅ No Xcode needed
- ✅ 5 minutes
- ⚠️ Unsigned (dev only)

### Best Long-term: Xcode Method (Method 1)
- ✅ Proper app bundle
- ✅ Can distribute
- ⚠️ Requires Xcode

### My Recommendation:
Start with **Method 3** (Developer Mode) for testing!  
If you like it, build properly with **Method 1** (Xcode).

---

## 🚀 Quick Start (Right Now!)

**Easiest way to test:**

```bash
# 1. Start the server
cd /Users/cameronhill/botproj.1
./start-web-server.sh

# 2. In Safari:
# - Settings → Advanced → Show Develop menu
# - Develop → Allow Unsigned Extensions
# - Develop → Web Extension Converter
# - Select: safari-extension-source folder
# - Click Run

# 3. Use it!
# - Visit any webpage
# - Select text
# - Right-click → Analyze with AI
```

---

## 📞 Need Help?

**Option 1**: Use the Chrome version (works in Brave, Edge, Arc too!)  
**Option 2**: I can build the Safari extension for you  
**Option 3**: Use Terminal mode (no extension needed)  

---

## ✅ Summary

For Safari, you have 3 options:

1. **Quick Test** (5 min): Developer mode + unsigned
2. **Proper Build** (15 min): Xcode project
3. **Use Chrome Instead** (2 min): Chrome/Brave extension works great!

**I recommend**: Try Chrome extension first while I set up proper Safari version! 

Chrome/Brave work great on Mac and are easier to set up. Want to do that instead?





