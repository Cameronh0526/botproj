// Content script loaded
console.log('AI Screen Reader content script loaded');

// Track text selection and show hint
let selectionHintTimeout;
document.addEventListener('mouseup', () => {
  const selectedText = window.getSelection().toString().trim();
  
  if (selectedText.length > 0) {
    clearTimeout(selectionHintTimeout);
    selectionHintTimeout = setTimeout(() => {
      showSelectionHint();
    }, 500); // Show hint after 500ms of stable selection
  } else {
    hideSelectionHint();
  }
});

// Listen for messages from popup
chrome.runtime.onMessage.addListener((request, sender, sendResponse) => {
  console.log('Content script received message:', request.action);
  
  if (request.action === 'showLoading') {
    showLoadingIndicator();
    hideSelectionHint(); // Hide hint when loading starts
    sendResponse({ success: true });
  } else if (request.action === 'hideLoading') {
    hideLoadingIndicator();
    sendResponse({ success: true });
  } else if (request.action === 'showResults') {
    hideLoadingIndicator();
    showResultsOverlay(request.data);
    sendResponse({ success: true });
  } else if (request.action === 'showQuestionPrompt') {
    showQuestionPrompt();
    sendResponse({ success: true });
  }
  
  return true; // Keep the message channel open for async response
});

// Show results in a beautiful overlay
function showResultsOverlay(data) {
  // Remove existing overlay
  const existing = document.getElementById('ai-screen-reader-overlay');
  if (existing) existing.remove();
  
  // Create overlay
  const overlay = document.createElement('div');
  overlay.id = 'ai-screen-reader-overlay';
  overlay.innerHTML = `
    <div class="ai-overlay-backdrop"></div>
    <div class="ai-overlay-content">
      <div class="ai-overlay-header">
        <h2>🤖 AI Analysis</h2>
        <button class="ai-overlay-close">✕</button>
      </div>
      <div class="ai-overlay-body">
        <div class="ai-section">
          <h3>📝 Extracted Text</h3>
          <div class="ai-text">${escapeHtml(data.extractedText || data.text)}</div>
        </div>
        ${data.aiResponse ? `
          <div class="ai-section ai-response">
            <h3>💡 AI Insights</h3>
            <div class="ai-text">${escapeHtml(data.aiResponse)}</div>
          </div>
        ` : ''}
      </div>
    </div>
  `;
  
  document.body.appendChild(overlay);
  
  // Close button
  overlay.querySelector('.ai-overlay-close').addEventListener('click', () => {
    overlay.remove();
  });
  
  // Close on Escape
  document.addEventListener('keydown', function escapeHandler(e) {
    if (e.key === 'Escape') {
      overlay.remove();
      document.removeEventListener('keydown', escapeHandler);
    }
  });
}

// Show question prompt
function showQuestionPrompt() {
  const question = prompt('What would you like to know about the selected text?');
  
  if (!question) return;
  
  const selectedText = window.getSelection().toString();
  
  if (!selectedText) {
    alert('Please select some text first!');
    return;
  }
  
  // Send to server with question
  fetch('http://localhost:5000/api/analyze', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      text: selectedText,
      question: question
    })
  })
  .then(response => response.json())
  .then(data => showResultsOverlay(data))
  .catch(error => {
    alert('Error: Make sure the local server is running!');
    console.error(error);
  });
}

// Escape HTML to prevent XSS and format markdown bold
function escapeHtml(text) {
  const div = document.createElement('div');
  div.textContent = text;
  let html = div.innerHTML;
  
  // Convert **bold** markdown to <strong> tags
  html = html.replace(/\*\*(.*?)\*\*/g, '<strong>$1</strong>');
  
  // Convert newlines to <br>
  html = html.replace(/\n/g, '<br>');
  
  return html;
}

// Show loading indicator
function showLoadingIndicator() {
  // Remove existing loading indicator
  hideLoadingIndicator();
  
  // Create loading indicator
  const loading = document.createElement('div');
  loading.id = 'ai-screen-reader-loading';
  loading.innerHTML = `
    <div class="ai-loading-content">
      <div class="ai-loading-spinner"></div>
      <div class="ai-loading-text">🤖 AI is analyzing...</div>
    </div>
  `;
  
  document.body.appendChild(loading);
}

// Hide loading indicator
function hideLoadingIndicator() {
  const existing = document.getElementById('ai-screen-reader-loading');
  if (existing) existing.remove();
}

// Show selection hint
function showSelectionHint() {
  // Remove existing hint
  hideSelectionHint();
  
  // Get selection position
  const selection = window.getSelection();
  if (!selection.rangeCount) return;
  
  const range = selection.getRangeAt(0);
  const rect = range.getBoundingClientRect();
  
  // Detect OS for correct keyboard hint
  const isMac = navigator.platform.toUpperCase().indexOf('MAC') >= 0;
  const shortcut = isMac ? '⌘.' : 'Ctrl+.';
  
  // Create hint
  const hint = document.createElement('div');
  hint.id = 'ai-selection-hint';
  hint.innerHTML = `
    <div class="ai-hint-content">
      <span class="ai-hint-icon">🤖</span>
      <span class="ai-hint-text">Press <kbd>${shortcut}</kbd> or right-click</span>
    </div>
  `;
  
  // Position hint below selection
  hint.style.position = 'absolute';
  hint.style.left = `${rect.left + window.scrollX}px`;
  hint.style.top = `${rect.bottom + window.scrollY + 8}px`;
  hint.style.zIndex = '2147483646';
  
  document.body.appendChild(hint);
  
  // Auto-hide after 3 seconds
  setTimeout(() => {
    hideSelectionHint();
  }, 3000);
}

// Hide selection hint
function hideSelectionHint() {
  const existing = document.getElementById('ai-selection-hint');
  if (existing) existing.remove();
}

