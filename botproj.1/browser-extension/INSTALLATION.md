# 🚀 AI Screen Reader - Installation Guide

## ⚡ **Quick Install (5 minutes)**

### **1. Get OpenAI API Key**
- Go to: https://platform.openai.com/api-keys
- Sign up and create a new key
- Add $5-10 billing credit
- Copy your key (starts with `sk-proj-...`)

### **2. Install Extension**
1. **Unzip** this folder
2. Open Chrome → `chrome://extensions/`
3. Enable **"Developer mode"** (top-right toggle)
4. Click **"Load unpacked"**
5. Select this folder
6. ✅ Extension installed!

### **3. Get the Server**
Contact the person who shared this with you for:
- The complete project folder (botproj.1)
- Server setup instructions

### **4. Configure & Start**
```bash
cd botproj.1
dotnet user-secrets init
dotnet user-secrets set "ApiSettings:Provider" "openai"
dotnet user-secrets set "ApiSettings:ApiKey" "YOUR-KEY-HERE"
./start-web-server.sh
```

### **5. Use It!**
1. Go to any webpage
2. Select text
3. Right-click → "Analyze with AI"
4. See instant answers! ✨

---

## 🎯 **Features:**

- 📝 **Homework Helper** - Get answers to questions
- ✍️ **Fill-in-blanks** - Get exact words
- 🎓 **Multiple choice** - See correct options
- ⚡ **Super fast** - 2 second responses
- 🌟 **Gold highlighting** - Answers stand out
- 🔒 **Private** - Your data stays secure

---

## ⌨️ **Keyboard Shortcut (Optional):**

1. Go to `chrome://extensions/shortcuts`
2. Find "AI Screen Reader"
3. Set `Command+Period` (⌘.)
4. Now: Select text → Press ⌘. → Instant answer!

---

## 💰 **Cost:**

- About **$0.01 per 100 questions**
- Very affordable for students!

---

**Need help?** Check `SHARE-WITH-FRIENDS.md` for full instructions!





