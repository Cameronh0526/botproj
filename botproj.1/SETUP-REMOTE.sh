#!/bin/bash
# Script to set up GitHub remote and push

echo "Setting up GitHub remote for 'botproj' repository..."
echo ""

# Get GitHub username
read -p "Enter your GitHub username: " username

if [ -z "$username" ]; then
    echo "Username required. Exiting."
    exit 1
fi

# Remove existing remote if any
git remote remove origin 2>/dev/null

# Add remote
git remote add origin "https://github.com/$username/botproj.git"

echo ""
echo "Remote configured."
echo ""
echo "Next steps:"
echo "1. Make sure you've created the 'botproj' repository on GitHub:"
echo "   https://github.com/new?name=botproj"
echo "   - Name: botproj"
echo "   - Private (recommended) or Public"
echo "   - Don't initialize with README"
echo ""
echo "2. Then run this command to push:"
echo "   git push -u origin main"
echo ""
echo "Or run this script again with --push flag to push automatically:"
echo "   ./SETUP-REMOTE.sh --push"

if [ "$1" == "--push" ]; then
    echo ""
    echo "Pushing to GitHub..."
    git push -u origin main
    if [ $? -eq 0 ]; then
        echo ""
        echo "Successfully pushed to GitHub."
        echo "   View your repo: https://github.com/$username/botproj"
    else
        echo ""
        echo "Push failed. Make sure:"
        echo "   1. The repository 'botproj' exists on GitHub"
        echo "   2. You have push access"
        echo "   3. You're authenticated (GitHub may prompt for credentials)"
    fi
fi
