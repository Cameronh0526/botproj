╔══════════════════════════════════════════════════════════════╗
║         AI Screen Reader - Complete Package                  ║
╚══════════════════════════════════════════════════════════════╝

📦 WHAT'S INCLUDED:
  ✅ Browser extension (Chrome)
  ✅ Web server code (.NET)
  ✅ Setup scripts
  ✅ Complete instructions

🚀 QUICK START:

1. Extract this ZIP file to a folder

2. Get an OpenAI API key:
   → https://platform.openai.com/api-keys
   → Add $5-10 billing credit

3. Install .NET 9.0:
   Mac:    brew install dotnet
   Windows: Download from dotnet.microsoft.com

4. Configure API key:
   cd /path/to/extracted/folder
   dotnet user-secrets init
   dotnet user-secrets set "ApiSettings:ApiKey" "YOUR-KEY-HERE"
   dotnet user-secrets set "ApiSettings:Provider" "openai"
   dotnet user-secrets set "ApiSettings:Model" "gpt-4o-mini"

5. Start the server:
   ./start-web-server.sh
   (Keep terminal open!)

6. Install extension:
   → Open Chrome
   → Go to chrome://extensions/
   → Enable "Developer mode"
   → Click "Load unpacked"
   → Select the "browser-extension" folder

7. Use it:
   → Select text on any webpage
   → Right-click → "Analyze with AI 🤖"
   → Or press Command+Period (⌘.)

📖 FULL INSTRUCTIONS:
   See SHARE-WITH-FRIENDS.md for detailed setup guide

💡 TIPS:
   - Server must be running for extension to work
   - Works on any website
   - ESC key closes the overlay
   - Keyboard shortcut is faster than right-click

❓ TROUBLESHOOTING:
   - "Demo mode" = API key not configured
   - "Nothing happens" = Server not running
   - Check terminal for error messages

═══════════════════════════════════════════════════════════════

