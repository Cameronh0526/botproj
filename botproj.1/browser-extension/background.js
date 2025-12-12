// Handle keyboard shortcuts
chrome.commands.onCommand.addListener(async (command) => {
  const [tab] = await chrome.tabs.query({ active: true, currentWindow: true });
  
  if (command === 'capture-selection') {
    try {
      console.log('Keyboard shortcut triggered!');
      
      // Get selected text from the page
      const results = await chrome.scripting.executeScript({
        target: { tabId: tab.id },
        func: () => window.getSelection().toString()
      });
      
      if (results && results[0] && results[0].result) {
        const selectedText = results[0].result;
        console.log('Selected text:', selectedText);
        
        // Show loading
        chrome.tabs.sendMessage(tab.id, { action: 'showLoading' });
        
        // Analyze the text
        const response = await fetch('http://localhost:5000/api/analyze', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ text: selectedText })
        });
        
        if (!response.ok) {
          throw new Error(`Server error: ${response.status} ${response.statusText}`);
        }
        
        const responseText = await response.text();
        if (!responseText) {
          throw new Error('Empty response from server');
        }
        
        const data = JSON.parse(responseText);
        console.log('Got response:', data);
        
        chrome.tabs.sendMessage(tab.id, {
          action: 'showResults',
          data: data
        });
      } else {
        console.log('No text selected');
        chrome.scripting.executeScript({
          target: { tabId: tab.id },
          func: () => alert('Please select some text first!')
        });
      }
    } catch (error) {
      console.error('Error:', error);
      chrome.tabs.sendMessage(tab.id, { action: 'hideLoading' });
      
      // Show error to user
      chrome.scripting.executeScript({
        target: { tabId: tab.id },
        func: (errorMsg) => {
          alert('AI Screen Reader Error:\n\n' + errorMsg + '\n\nMake sure the local server is running:\n./start-web-server.sh');
        },
        args: [error.message]
      });
    }
  }
});

// Context menu
chrome.runtime.onInstalled.addListener(() => {
  chrome.contextMenus.create({
    id: 'analyzeSelection',
    title: 'Analyze with AI 🤖',
    contexts: ['selection']
  });
  
  chrome.contextMenus.create({
    id: 'askQuestion',
    title: 'Ask Question about Selection 💬',
    contexts: ['selection']
  });
});

// Handle context menu clicks
chrome.contextMenus.onClicked.addListener(async (info, tab) => {
  if (info.menuItemId === 'analyzeSelection') {
    try {
      console.log('Analyzing selection:', info.selectionText);
      
      // Show loading indicator immediately
      chrome.tabs.sendMessage(tab.id, {
        action: 'showLoading'
      });
      
      const response = await fetch('http://localhost:5000/api/analyze', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ text: info.selectionText })
      });
      
      if (!response.ok) {
        throw new Error(`Server responded with ${response.status}: ${response.statusText}`);
      }
      
      const responseText = await response.text();
      if (!responseText) {
        throw new Error('Empty response from server');
      }
      
      const data = JSON.parse(responseText);
      console.log('Received data:', data);
      
      // Send message to content script
      chrome.tabs.sendMessage(tab.id, {
        action: 'showResults',
        data: data
      }, (response) => {
        // Check if content script received the message
        if (chrome.runtime.lastError) {
          console.error('Content script error:', chrome.runtime.lastError);
          // Show alert in the page
          chrome.scripting.executeScript({
            target: { tabId: tab.id },
            func: (errorMsg) => {
              alert('AI Screen Reader Error:\n\n' + errorMsg + '\n\nPlease refresh the page and try again.');
            },
            args: ['Content script not loaded. The extension may need to be reloaded.']
          });
        }
      });
    } catch (error) {
      console.error('Error:', error);
      
      // Hide loading indicator
      chrome.tabs.sendMessage(tab.id, {
        action: 'hideLoading'
      });
      
      // Show error to user
      chrome.scripting.executeScript({
        target: { tabId: tab.id },
        func: (errorMsg) => {
          alert('AI Screen Reader Error:\n\n' + errorMsg + '\n\nMake sure the local server is running:\n./start-web-server.sh');
        },
        args: [error.message]
      });
    }
  } else if (info.menuItemId === 'askQuestion') {
    chrome.tabs.sendMessage(tab.id, {
      action: 'showQuestionPrompt'
    }, (response) => {
      if (chrome.runtime.lastError) {
        console.error('Content script error:', chrome.runtime.lastError);
        chrome.scripting.executeScript({
          target: { tabId: tab.id },
          func: () => {
            alert('AI Screen Reader Error:\n\nContent script not loaded. Please refresh the page and try again.');
          }
        });
      }
    });
  }
});

