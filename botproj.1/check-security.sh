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
    grep -i "api.*key" appsettings.json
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

# Check .gitignore
echo ""
echo "4. Checking .gitignore..."
if grep -qi "secret" .gitignore; then
    echo "✅ .gitignore includes secrets"
else
    echo "⚠️  WARNING: .gitignore may not exclude secrets"
fi

echo ""
echo "✅ Security check passed! Safe to commit."

