// Handle keyboard shortcuts
chrome.commands.onCommand.addListener(async (command) => {
  const [tab] = await chrome.tabs.query({ active: true, currentWindow: true });
  
  if (command === 'capture-selection') {
    chrome.tabs.sendMessage(tab.id, { action: 'captureSelection' });
  } else if (command === 'capture-visible') {
    chrome.tabs.sendMessage(tab.id, { action: 'captureVisible' });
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
      const response = await fetch('http://localhost:5000/api/analyze', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ text: info.selectionText })
      });
      
      const data = await response.json();
      
      chrome.tabs.sendMessage(tab.id, {
        action: 'showResults',
        data: data
      });
    } catch (error) {
      console.error('Error:', error);
    }
  } else if (info.menuItemId === 'askQuestion') {
    chrome.tabs.sendMessage(tab.id, {
      action: 'showQuestionPrompt'
    });
  }
});

