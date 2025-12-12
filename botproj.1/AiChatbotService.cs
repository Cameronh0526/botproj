using System.Text;
using Newtonsoft.Json;

namespace ScreenReaderBot;

public class AiChatbotService
{
    private readonly HttpClient _httpClient;
    private readonly string? _apiKey;
    private readonly string _provider;
    private readonly string _model;
    private readonly List<ChatMessage> _conversationHistory;

    public AiChatbotService(string? apiKey, string provider = "openai", string? model = null)
    {
        _httpClient = new HttpClient();
        _httpClient.Timeout = TimeSpan.FromSeconds(15); // Fast timeout
        
        // Validate and clean API key
        _apiKey = string.IsNullOrWhiteSpace(apiKey) || apiKey == "your-api-key-here" ? null : apiKey?.Trim();
        _provider = provider.ToLower();
        _conversationHistory = new List<ChatMessage>();
        
        // Set default model based on provider if not specified
        _model = model ?? (_provider == "anthropic" ? "claude-3-5-sonnet-20241022" : "gpt-4o");

        // Only set headers if we have a valid API key
        if (!string.IsNullOrWhiteSpace(_apiKey))
        {
            if (_provider == "openai")
            {
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
            }
            else if (_provider == "anthropic")
            {
                _httpClient.DefaultRequestHeaders.Add("x-api-key", _apiKey);
                _httpClient.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01"); // Latest stable API version
            }
        }
    }
    
    public bool HasApiKey()
    {
        return !string.IsNullOrWhiteSpace(_apiKey);
    }

    public async Task<string> GetResponseAsync(string screenText, string? userQuery = null)
    {
        // Check if we have a valid API key before attempting API call
        if (!HasApiKey())
        {
            Console.WriteLine("⚠️  No API key available, returning demo response");
            return await GetMockResponseAsync(screenText, userQuery);
        }

        var prompt = BuildPrompt(screenText, userQuery);
        _conversationHistory.Add(new ChatMessage { Role = "user", Content = prompt });

        string response;

        try
        {
            response = _provider switch
            {
                "openai" => await GetOpenAiResponseAsync(),
                "anthropic" => await GetAnthropicResponseAsync(),
                _ => await GetMockResponseAsync(screenText, userQuery)
            };

            _conversationHistory.Add(new ChatMessage { Role = "assistant", Content = response });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️  API Error: {ex.Message}");
            response = await GetMockResponseAsync(screenText, userQuery);
        }

        return response;
    }

    private string BuildPrompt(string screenText, string? userQuery)
    {
        var sb = new StringBuilder();
        
        // Detect if it's a question or fill-in-the-blank
        bool isQuestion = screenText.Contains("?") || 
                         screenText.Contains("___") || 
                         screenText.Contains("What") || 
                         screenText.Contains("Which") || 
                         screenText.Contains("Who") || 
                         screenText.Contains("Where") || 
                         screenText.Contains("When") || 
                         screenText.Contains("How") ||
                         screenText.Contains("a)") || screenText.Contains("b)") || screenText.Contains("c)") ||
                         screenText.Contains("A)") || screenText.Contains("B)") || screenText.Contains("C)");
        
        if (isQuestion)
        {
            sb.AppendLine("CRITICAL: You MUST be 100% accurate. This is a test/exam question.");
            sb.AppendLine("ONLY provide the correct answer. Do NOT guess. Put answer in **bold**.");
            sb.AppendLine("If you're not certain, say 'Need more context' - NEVER provide wrong answers.");
            if (screenText.Contains("a)") || screenText.Contains("A)"))
            {
                sb.AppendLine("Multiple choice: Analyze carefully. Only respond with the correct letter and answer.");
            }
            if (screenText.Contains("___"))
            {
                sb.AppendLine("Fill-in-blank: provide the necessary information to answer the question.");
            }
            sb.AppendLine("\nQuestion:");
            sb.AppendLine(screenText);
        }
        else if (!string.IsNullOrWhiteSpace(userQuery))
        {
            sb.AppendLine($"CRITICAL: Be 100% accurate. Answer with verified facts only. Put key info in **bold**. No guessing: {userQuery}");
            sb.AppendLine($"Context: {screenText}");
        }
        else
        {
            sb.AppendLine("Summarize accurately in 1 sentence. Put **key terms** in bold:");
            sb.AppendLine(screenText);
        }

        return sb.ToString();
    }

    private async Task<string> GetOpenAiResponseAsync()
    {
        var requestBody = new
        {
            model = _model,
            messages = _conversationHistory.Select(m => new { role = m.Role, content = m.Content }).ToArray(),
            temperature = 0.0,
            max_tokens = 80
        };

        var content = new StringContent(
            JsonConvert.SerializeObject(requestBody),
            Encoding.UTF8,
            "application/json"
        );

        var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
        response.EnsureSuccessStatusCode();

        var responseBody = await response.Content.ReadAsStringAsync();
        dynamic result = JsonConvert.DeserializeObject(responseBody)!;

        return result.choices[0].message.content.ToString();
    }

    private async Task<string> GetAnthropicResponseAsync()
    {
        var requestBody = new
        {
            model = _model,
            max_tokens = 80,
            messages = _conversationHistory.Select(m => new { role = m.Role, content = m.Content }).ToArray()
        };

        var content = new StringContent(
            JsonConvert.SerializeObject(requestBody),
            Encoding.UTF8,
            "application/json"
        );

        var response = await _httpClient.PostAsync("https://api.anthropic.com/v1/messages", content);
        response.EnsureSuccessStatusCode();

        var responseBody = await response.Content.ReadAsStringAsync();
        dynamic result = JsonConvert.DeserializeObject(responseBody)!;

        return result.content[0].text.ToString();
    }

    private Task<string> GetMockResponseAsync(string screenText, string? userQuery)
    {
        var wordCount = screenText.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
        var lineCount = screenText.Split('\n').Length;

        var response = $@"[DEMO MODE - No API key configured]

📊 Screen Content Analysis:
• Text Length: {screenText.Length} characters
• Word Count: {wordCount} words
• Lines: {lineCount}

{(userQuery != null ? $"Your Question: {userQuery}\n\n" : "")}To get AI-powered responses, please configure your API key in appsettings.json.

Supported providers:
- OpenAI (GPT-4)
- Anthropic (Claude)

First 200 characters of captured text:
{(screenText.Length > 200 ? screenText.Substring(0, 200) + "..." : screenText)}";

        return Task.FromResult(response);
    }

    public void ClearHistory()
    {
        _conversationHistory.Clear();
    }

    public int GetHistoryCount()
    {
        return _conversationHistory.Count;
    }

    private class ChatMessage
    {
        public string Role { get; set; } = "";
        public string Content { get; set; } = "";
    }
}

