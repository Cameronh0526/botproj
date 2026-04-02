// Listen for messages from popup
chrome.runtime.onMessage.addListener((request, sender, sendResponse) => {
  if (request.action === 'showResults') {
    showResultsOverlay(request.data);
  } else if (request.action === 'showQuestionPrompt') {
    showQuestionPrompt();
  }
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
        <h2>AI Analysis</h2>
        <button class="ai-overlay-close" aria-label="Close">X</button>
      </div>
      <div class="ai-overlay-body">
        <div class="ai-section">
          <h3>Extracted text</h3>
          <div class="ai-text">${escapeHtml(data.extractedText || data.text)}</div>
        </div>
        ${data.aiResponse ? `
          <div class="ai-section ai-response">
            <h3>AI insights</h3>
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
  
  // Close on backdrop click
  overlay.querySelector('.ai-overlay-backdrop').addEventListener('click', () => {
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

// Escape HTML to prevent XSS
function escapeHtml(text) {
  const div = document.createElement('div');
  div.textContent = text;
  return div.innerHTML.replace(/\n/g, '<br>');
}

