using CC_ChatApp.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CC_ChatApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly ChatQueueService _chatQueueService;
        private readonly AgentService _agentService;

        public ChatController(ChatQueueService chatQueueService, AgentService agentService)
        {
            _chatQueueService = chatQueueService;
            _agentService = agentService;
        }

        [HttpPost("start")]
        public IActionResult StartChatSession()
        {
            if (_chatQueueService.TryCreateSession(out var session))
            {
                _chatQueueService.ProcessQueue(_agentService);
                return Ok(new
                {
                    SessionId = session.SessionId,
                    Status = "Connected",
                    Timestamp = DateTime.UtcNow
                });
            }

            return StatusCode(503, new
            {
                Error = "No agents available or queue is full",
                Timestamp = DateTime.UtcNow
            });
        }

        [HttpPost("poll/{sessionId}")]
        public IActionResult PollSession(Guid sessionId)
        {
            // In a real implementation, you would track sessions and update LastPollTime
            return Ok("Session is active");
        }
    }
}
