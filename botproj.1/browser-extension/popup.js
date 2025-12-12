// Status display helper
function showStatus(message, type = 'info') {
  const statusDiv = document.getElementById('status');
  statusDiv.textContent = message;
  statusDiv.className = `status ${type}`;
  statusDiv.style.display = 'block';
  
  setTimeout(() => {
    statusDiv.style.display = 'none';
  }, 3000);
}

// Capture selected text
document.getElementById('captureSelection').addEventListener('click', async () => {
  try {
    const [tab] = await chrome.tabs.query({ active: true, currentWindow: true });
    
    const result = await chrome.scripting.executeScript({
      target: { tabId: tab.id },
      function: () => window.getSelection().toString()
    });
    
    const selectedText = result[0].result;
    
    if (!selectedText || selectedText.trim() === '') {
      showStatus('Please select some text first!', 'error');
      return;
    }
    
    showStatus('Processing...', 'info');
    
    // Send to local server
    const response = await fetch('http://localhost:5000/api/analyze', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ text: selectedText })
    });
    
    if (!response.ok) throw new Error('Server not running');
    
    const data = await response.json();
    
    // Show results in content script overlay
    await chrome.tabs.sendMessage(tab.id, {
      action: 'showResults',
      data: data
    });
    
    showStatus('Analysis complete!', 'success');
    
  } catch (error) {
    console.error('Error:', error);
    showStatus('Error: Make sure the local server is running!', 'error');
  }
});

// Capture visible page
document.getElementById('captureVisible').addEventListener('click', async () => {
  try {
    const [tab] = await chrome.tabs.query({ active: true, currentWindow: true });
    
    showStatus('Capturing page...', 'info');
    
    const result = await chrome.scripting.executeScript({
      target: { tabId: tab.id },
      function: () => document.body.innerText
    });
    
    const pageText = result[0].result;
    
    // Send to local server
    const response = await fetch('http://localhost:5000/api/analyze', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ text: pageText })
    });
    
    if (!response.ok) throw new Error('Server not running');
    
    const data = await response.json();
    
    // Show results
    await chrome.tabs.sendMessage(tab.id, {
      action: 'showResults',
      data: data
    });
    
    showStatus('Analysis complete!', 'success');
    
  } catch (error) {
    console.error('Error:', error);
    showStatus('Error: ' + error.message, 'error');
  }
});

// Ask question
document.getElementById('askQuestion').addEventListener('click', async () => {
  try {
    const [tab] = await chrome.tabs.query({ active: true, currentWindow: true });
    
    await chrome.tabs.sendMessage(tab.id, {
      action: 'showQuestionPrompt'
    });
    
    window.close();
    
  } catch (error) {
    console.error('Error:', error);
    showStatus('Error: ' + error.message, 'error');
  }
});

// Settings
document.getElementById('settings').addEventListener('click', () => {
  chrome.runtime.openOptionsPage();
});

// Check if server is running on load
window.addEventListener('load', async () => {
  try {
    const response = await fetch('http://localhost:5000/api/health', {
      method: 'GET'
    });
    
    if (response.ok) {
      showStatus('✅ Server connected', 'success');
    }
  } catch (error) {
    showStatus('⚠️ Server not running - Start with: dotnet run --urls=http://localhost:5000', 'error');
  }
});





