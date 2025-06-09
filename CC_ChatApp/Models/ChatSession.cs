namespace CC_ChatApp.Models
{
    public class ChatSession
    {
        public Guid SessionId { get; } = Guid.NewGuid();
        public DateTime CreatedAt { get; } = DateTime.UtcNow;
        public DateTime LastPollTime { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public Agent AssignedAgent { get; set; }
    }
}
