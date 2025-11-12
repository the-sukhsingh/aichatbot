using aichatbot.Models;
using aichatbot.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace aichatbot.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly GeminiService _geminiService;
        private readonly ILogger<ChatController> _logger;

        public ChatController(GeminiService geminiService, ILogger<ChatController> logger)
        {
            _geminiService = geminiService;
            _logger = logger;
        }

        [HttpPost("stream")]
        public async Task StreamChat([FromBody] ChatRequest request)
        {
            Response.Headers.Append("Content-Type", "text/event-stream");
            Response.Headers.Append("Cache-Control", "no-cache");
            Response.Headers.Append("Connection", "keep-alive");

            try
            {
                await foreach (var chunk in _geminiService.StreamChatResponseAsync(request.Message, request.History))
                {
                    var data = $"data: {chunk}\n\n";
                    await Response.Body.WriteAsync(Encoding.UTF8.GetBytes(data));
                    await Response.Body.FlushAsync();
                }

                // Signal end of stream
                await Response.Body.WriteAsync(Encoding.UTF8.GetBytes("data: [DONE]\n\n"));
                await Response.Body.FlushAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in chat stream");
                var error = $"data: Error: {ex.Message}\n\n";
                await Response.Body.WriteAsync(Encoding.UTF8.GetBytes(error));
                await Response.Body.FlushAsync();
            }
        }
    }
}
