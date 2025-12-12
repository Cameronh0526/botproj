# 🧭 Safari Extension Source Files

These files can be converted to a Safari extension using Xcode.

## Quick Build

```bash
cd /Users/cameronhill/botproj.1
./build-safari-extension.sh
```

This will:
1. Check if Xcode is installed
2. Convert these files to a Safari extension
3. Create an Xcode project
4. Open it for you

## Manual Build

If the script doesn't work:

### Method 1: Xcode Converter

```bash
xcrun safari-web-extension-converter . \
  --project-location .. \
  --app-name "AI Screen Reader" \
  --bundle-identifier "com.screenreader.safari" \
  --swift
```

### Method 2: Safari Developer Mode (Easiest!)

1. Safari → Settings → Advanced
2. Enable "Show Develop menu"
3. Safari → Develop → Allow Unsigned Extensions
4. Safari → Develop → Web Extension Converter
5. Select this folder
6. Click "Run"

Done! Extension appears in Safari.

## Requirements

- macOS 11+ (Big Sur or later)
- Safari 14+
- Xcode (for Method 1)

## Files

- `manifest.json` - Extension configuration (Safari v2 format)
- `popup.html` - Extension popup UI
- `popup.js` - Popup functionality
- `content.js` - Page interaction script
- `content.css` - Overlay styles
- `background.js` - Background service worker
- `icons/` - Extension icons

## Testing

1. Start the backend server:
   ```bash
   cd /Users/cameronhill/botproj.1
   ./start-web-server.sh
   ```

2. Load extension (using Method 2 above)

3. Visit any webpage, select text, right-click!

## Differences from Chrome

Safari uses Manifest v2 (not v3 like Chrome), so:
- `browser_action` instead of `action`
- `background.scripts` instead of `service_worker`
- Different permission model

But the functionality is the same!

## Need Help?

See [SAFARI-SETUP.md](../SAFARI-SETUP.md) for detailed instructions.
