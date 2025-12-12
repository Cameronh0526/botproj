# 🔒 Pre-Publish Security Checklist

**BEFORE publishing to GitHub (public or private), verify:**

## ✅ API Key Security

- [ ] **No real API keys in code** - Only placeholders like `"your-api-key-here"`
- [ ] **appsettings.json** - Contains only placeholder: `"your-api-key-here"`
- [ ] **No secrets.json** - File doesn't exist or is in `.gitignore`
- [ ] **No .env files** - No environment variable files committed
- [ ] **No hardcoded keys** - Search codebase for `sk-` or `sk-ant-` patterns

## ✅ Files to Exclude

- [ ] **secrets.json** - In `.gitignore` ✅
- [ ] **appsettings.Development.json** - In `.gitignore` ✅
- [ ] **bin/** and **obj/** - In `.gitignore` ✅
- [ ] **Package ZIP files** - In `.gitignore` ✅

## ✅ Verification Commands

Run these before committing:

```bash
# 1. Search for real API keys (should return nothing)
grep -r "sk-[a-zA-Z0-9]\{20,\}" . --exclude-dir=.git --exclude-dir=bin --exclude-dir=obj

# 2. Check for secrets.json (should not exist or be ignored)
find . -name "secrets.json" -not -path "./.git/*"

# 3. Verify appsettings.json only has placeholder
grep -i "api.*key" appsettings.json
# Should show: "ApiKey": "your-api-key-here"

# 4. Check .gitignore includes secrets
grep -i "secret" .gitignore
```

## ✅ What's Safe to Commit

✅ **Safe to commit:**
- `appsettings.json` with placeholder `"your-api-key-here"`
- All `.cs` source files
- Documentation files
- Browser extension code
- Configuration files with placeholders

❌ **NEVER commit:**
- Real API keys (any string starting with `sk-` or `sk-ant-`)
- `secrets.json` files
- `.env` files with real keys
- Any file containing actual credentials

## 🚀 Publishing Instructions

### Option 1: Private Repository (Recommended if unsure)

```bash
# Initialize git
git init

# Add all files (gitignore will exclude secrets)
git add .

# Verify what will be committed
git status

# Commit
git commit -m "Initial commit: AI Screen Reader extension"

# Create private repo on GitHub, then:
git remote add origin https://github.com/YOUR-USERNAME/YOUR-REPO.git
git branch -M main
git push -u origin main
```

**When creating the repo on GitHub:**
- ✅ Select **"Private"** repository
- ✅ Only you (and people you explicitly invite) can see it

### Option 2: Public Repository (If 100% sure no secrets)

Same steps as above, but:
- ✅ Select **"Public"** repository
- ⚠️ **Double-check** all items in checklist above
- ⚠️ Anyone on the internet can see your code

## 🔍 Final Security Scan

Before pushing, run this comprehensive check:

```bash
# Create a security check script
cat > check-security.sh << 'EOF'
#!/bin/bash
echo "🔒 Security Check Starting..."
echo ""

# Check for real API keys
echo "1. Checking for real API keys..."
if grep -r "sk-[a-zA-Z0-9]\{20,\}" . --exclude-dir=.git --exclude-dir=bin --exclude-dir=obj 2>/dev/null; then
    echo "❌ FOUND REAL API KEYS! DO NOT COMMIT!"
    exit 1
else
    echo "✅ No real API keys found"
fi

# Check appsettings.json
echo ""
echo "2. Checking appsettings.json..."
if grep -q '"ApiKey": "your-api-key-here"' appsettings.json; then
    echo "✅ appsettings.json has placeholder only"
else
    echo "⚠️  WARNING: appsettings.json may contain real key!"
fi

# Check for secrets files
echo ""
echo "3. Checking for secrets files..."
if find . -name "secrets.json" -not -path "./.git/*" 2>/dev/null | grep -q .; then
    echo "❌ FOUND secrets.json! Make sure it's in .gitignore!"
    exit 1
else
    echo "✅ No secrets.json found (or properly ignored)"
fi

echo ""
echo "✅ Security check passed! Safe to commit."
EOF

chmod +x check-security.sh
./check-security.sh
```

## 📝 Notes

- **User Secrets** are stored in `~/.microsoft/usersecrets/` (outside project) - safe
- **appsettings.json** with placeholder is safe to commit
- **Documentation** mentioning API keys is safe (they're just instructions)
- **Code** that reads API keys is safe (it doesn't contain the keys)

---

**When in doubt, use a PRIVATE repository!** You can always make it public later.

