#!/bin/bash

# AI Screen Reader - Safari Extension Builder
# This script creates a Safari extension from the web extension

set -e

echo "╔════════════════════════════════════════════════════════╗"
echo "║     🧭 Building Safari Extension...                   ║"
echo "╚════════════════════════════════════════════════════════╝"
echo ""

# Check if Xcode is installed
if ! command -v xcodebuild &> /dev/null; then
    echo "❌ Xcode not found!"
    echo ""
    echo "📥 Please install Xcode from the App Store:"
    echo "   1. Open App Store"
    echo "   2. Search for 'Xcode'"
    echo "   3. Click 'Get' (free, but large download)"
    echo ""
    echo "📝 Alternative: Use the Chrome/Brave extension instead!"
    echo "   It's easier and works great on macOS."
    echo ""
    exit 1
fi

# Check if safari-web-extension-converter is available
if ! command -v xcrun safari-web-extension-converter &> /dev/null; then
    echo "⚠️  Safari Web Extension Converter not found!"
    echo ""
    echo "📥 Make sure you have:"
    echo "   1. Full Xcode installed (not just Command Line Tools)"
    echo "   2. Opened Xcode at least once"
    echo "   3. Agreed to license terms"
    echo ""
    echo "🔄 Try opening Xcode now, then run this script again."
    echo ""
    exit 1
fi

cd "$(dirname "$0")"

echo "📁 Preparing extension files..."

# Remove old project if exists
rm -rf "AI Screen Reader.xcodeproj" "AI Screen Reader" 2>/dev/null || true

echo "🔨 Converting to Safari extension..."
echo ""

# Convert using Apple's tool
xcrun safari-web-extension-converter \
  safari-extension-source \
  --project-location . \
  --app-name "AI Screen Reader" \
  --bundle-identifier "com.screenreader.safari" \
  --swift \
  --force \
  --no-prompt

if [ $? -eq 0 ]; then
    echo ""
    echo "✅ Safari extension project created successfully!"
    echo ""
    echo "📋 Next steps:"
    echo "   1. Open 'AI Screen Reader.xcodeproj' in Xcode"
    echo "   2. Click the Play button (▶️) to build and run"
    echo "   3. The app will open - click 'Quit and Open Safari Settings'"
    echo "   4. Enable the extension in Safari → Settings → Extensions"
    echo ""
    echo "🚀 Opening Xcode project..."
    open "AI Screen Reader.xcodeproj"
else
    echo ""
    echo "❌ Conversion failed!"
    echo ""
    echo "💡 Alternative options:"
    echo "   1. Use Safari Developer mode (see SAFARI-SETUP.md)"
    echo "   2. Use Chrome/Brave extension instead"
    echo "   3. Use terminal mode (dotnet run)"
    echo ""
fi





