#!/bin/bash
echo "Creating GitHub repository 'botproj'..."
echo ""
echo "Please follow these steps:"
echo ""
echo "1. Go to: https://github.com/new"
echo "2. Repository name: botproj"
echo "3. Description: AI Screen Reader browser extension"
echo "4. Select: Private (recommended) or Public"
echo "5. DO NOT initialize with README, .gitignore, or license"
echo "6. Click 'Create repository'"
echo ""
echo "After creating the repo, run:"
echo "  git remote add origin https://github.com/YOUR-USERNAME/botproj.git"
echo "  git push -u origin main"
echo ""
echo "Or if you want me to try automatically, provide your GitHub username:"
read -p "GitHub username (or press Enter to skip): " username
if [ ! -z "$username" ]; then
    git remote add origin https://github.com/$username/botproj.git 2>/dev/null
    echo ""
    echo "Remote added. Now create the repo on GitHub, then run:"
    echo "   git push -u origin main"
fi
