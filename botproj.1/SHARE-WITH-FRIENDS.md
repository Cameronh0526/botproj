# 🎁 Share AI Screen Reader with Friends

## 📦 **What to Share:**

**EASIEST WAY**: Share the complete package:
- **`ai-screen-reader-complete.zip`** - Contains everything (extension + server code)

**OR** share separately:
- **`browser-extension/`** folder (or zip it)
- All the `.cs` files, `.csproj`, `appsettings.json`, `start-web-server.sh`

---

## 🚀 **Setup Instructions for Your Friends:**

### **Step 1: Extract the Package**

1. **Download** `ai-screen-reader-complete.zip`
2. **Unzip** it to a folder (e.g., Desktop or Documents)
3. You should see:
   - `browser-extension/` folder
   - `*.cs` files (server code)
   - `start-web-server.sh` script
   - This guide (`SHARE-WITH-FRIENDS.md`)

---

### **Step 2: Get an OpenAI API Key**

1. Go to: https://platform.openai.com/api-keys
2. Sign up (free account)
3. Add billing ($5-10 credit recommended)
4. Click "Create new secret key"
5. Copy the key (starts with `sk-proj-...`)

**Cost**: ~$0.01 per 100 questions (very cheap!)

---

### **Step 3: Install .NET 9.0** (if not installed)

**Mac**:
```bash
# Install using Homebrew
brew install dotnet
```

**Windows**: Download from https://dotnet.microsoft.com/download

**Linux**: 
```bash
sudo apt-get install -y dotnet-sdk-9.0
```

**Verify installation**:
```bash
dotnet --version
# Should show 9.0.x or higher
```

---

### **Step 4: Configure Your API Key**

```bash
# Navigate to the extracted folder
cd /path/to/extracted/folder

# Initialize user secrets
dotnet user-secrets init

# Add your API key (replace with YOUR actual key)
dotnet user-secrets set "ApiSettings:Provider" "openai"
dotnet user-secrets set "ApiSettings:ApiKey" "sk-proj-YOUR-KEY-HERE"
dotnet user-secrets set "ApiSettings:Model" "gpt-4o-mini"
```

**Important**: Replace `sk-proj-YOUR-KEY-HERE` with your actual API key!

---

### **Step 5: Start the Server**

```bash
# Make sure you're in the extracted folder
cd /path/to/extracted/folder

# Make the script executable (Mac/Linux)
chmod +x start-web-server.sh

# Start the server
./start-web-server.sh
```

**Windows users**: Run this instead:
```bash
dotnet run --project botproj.1.csproj
```

You should see:
```
✅ AI Provider: OPENAI
✅ Model: gpt-4o-mini
info: Now listening on: http://localhost:5000
```

**Keep this terminal window open!** (minimize it, don't close it)

---

### **Step 6: Install the Browser Extension**

1. **Open Chrome**
2. Go to: `chrome://extensions/`
3. **Enable "Developer mode"** (toggle in top-right corner)
4. Click **"Load unpacked"**
5. Navigate to the extracted folder
6. Select the **`browser-extension`** folder
7. Done! ✅ You should see "AI Screen Reader" in your extensions list

---

### **Step 7: Use It!**

1. **Visit any webpage** (Google, Reddit, course website, etc.)
2. **Select text** (homework question, article, etc.)
3. **Right-click** → "Analyze with AI 🤖"
4. **See the answer** in top-right corner with key info in **gold bold**!

**Keyboard Shortcut** (optional):
- Go to `chrome://extensions/shortcuts`
- Find "AI Screen Reader"
- Set `Command+Period` (⌘.) for "Analyze selected text"
- Select text → Press ⌘. → Instant answer!

---

### **Step 7: Use It!**

1. **Visit any webpage** (Google, Reddit, course website, etc.)
2. **Select text** (homework question, article, etc.)
3. **Right-click** → "Analyze with AI" 🤖
4. **See the answer** in top-right corner with key info in **gold bold**!

**Keyboard Shortcut** (optional):
- Go to `chrome://extensions/shortcuts`
- Set `Command+Period` (⌘.) for quick access
- Select text → Press ⌘. → Instant answer!

---

## 🎯 **Perfect for:**

- 📚 **Homework** - Get quick answers
- ✍️ **Test prep** - Study faster
- 📝 **Fill-in-blanks** - Get exact words
- 🧠 **Multiple choice** - See correct answers
- 📖 **Reading comprehension** - Quick summaries

---

## ⚡ **Features:**

✅ **Smart Detection**: Automatically recognizes questions, multiple choice, fill-in-blanks  
✅ **Bold Highlighting**: Answers appear in **bright gold**  
✅ **Super Fast**: ~2 second responses  
✅ **Accurate**: Temperature 0.0 for maximum correctness  
✅ **Non-blocking**: Appears in top-right, page stays usable  
✅ **Privacy**: Your data stays local, only text goes to OpenAI  

---

## 💰 **Cost:**

- **Setup**: $5-10 credit (lasts months)
- **Per question**: ~$0.0001 (basically free!)
- **100 questions**: ~$0.01
- **1000 questions**: ~$0.10

**Very affordable for students!**

---

## 🔐 **Security Note:**

- ✅ **Your API key is private** - don't share it!
- ✅ **Data is not stored** - only sent to OpenAI for analysis
- ✅ **Secure communication** - HTTPS only
- ✅ **No tracking** - completely private

---

## 🐛 **Troubleshooting:**

### **"Extension won't load"**
- Make sure you extracted the ZIP file
- Enable Developer mode in Chrome
- Try reloading the extension

### **"Nothing happens when I click Analyze"**
- Make sure the server is running (check terminal)
- Refresh the webpage
- Check that you configured your API key

### **"Demo mode" appears**
- Your API key isn't configured correctly
- Run the `dotnet user-secrets set` commands again
- Restart the server

### **"Insufficient quota" error**
- Add billing to your OpenAI account
- Add at least $5 credit

---

## 💡 **Tips:**

1. **Start server once** → Use all day → Stop when done
2. **Keyboard shortcut** is faster than right-click
3. **ESC key** closes the overlay quickly
4. **Works on any website** - tests, articles, PDFs, etc.

---

## 📞 **Questions?**

If something doesn't work:
1. Check the server is running (look for terminal window)
2. Make sure you're on a regular website (not chrome:// pages)
3. Try reloading the extension
4. Refresh the webpage

---

## 🎉 **You're All Set!**

Enjoy your AI-powered homework helper! 🚀🤖

---

**Made with ❤️ for students who want to learn faster**





