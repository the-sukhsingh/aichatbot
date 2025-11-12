using Mscc.GenerativeAI;

namespace aichatbot.Services
{
    public class GeminiService
    {
        private readonly string _apiKey;
        private readonly ILogger<GeminiService> _logger;

        public GeminiService(IConfiguration configuration, ILogger<GeminiService> logger)
        {
            _apiKey = configuration["Gemini:ApiKey"] ?? throw new InvalidOperationException("Gemini API Key not configured");
            _logger = logger;
        }

        public async IAsyncEnumerable<string> StreamChatResponseAsync(string userMessage, List<aichatbot.Models.ChatMessage> history)
        {
            var googleAI = new GoogleAI(_apiKey);
            var model = googleAI.GenerativeModel(Model.GeminiPro);

            // Build the full context from history
            var contextBuilder = new System.Text.StringBuilder();
            foreach (var msg in history)
            {
                if (msg.Role == "user")
                    contextBuilder.AppendLine($"User: {msg.Content}");
                else
                    contextBuilder.AppendLine($"Assistant: {msg.Content}");
            }
            contextBuilder.AppendLine($"User: {userMessage}");

            var fullPrompt = contextBuilder.ToString();

            // Stream response
            await foreach (var chunk in model.GenerateContentStream(fullPrompt))
            {
                var text = chunk?.Text;
                if (!string.IsNullOrEmpty(text))
                {
                    yield return text;
                }
            }
        }
    }
}
