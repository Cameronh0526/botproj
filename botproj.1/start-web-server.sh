#!/bin/bash

# AI Screen Reader - Web Server Launcher
# Double-click this file to start the server for the browser extension

cd "$(dirname "$0")"

echo "================================================================"
echo "     AI Screen Reader - Starting Web Server"
echo "================================================================"
echo ""

# Build the project
echo "Building project..."
dotnet build --configuration Release

if [ $? -ne 0 ]; then
    echo "Build failed!"
    echo "Press any key to exit..."
    read -n 1
    exit 1
fi

echo "Build successful."
echo ""

# Run the web server
echo "Starting web server on http://localhost:5000"
echo "Browser extension can connect to this URL."
echo ""
echo "To use:"
echo "   1. Install browser extension from: browser-extension/"
echo "   2. Visit any webpage"
echo "   3. Select text, right-click, choose Analyze with AI"
echo ""
echo "Press Ctrl+C to stop the server"
echo "================================================================"
echo ""

# Run in web mode
dotnet run --configuration Release -- --web
