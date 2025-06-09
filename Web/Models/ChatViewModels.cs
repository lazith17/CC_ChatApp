namespace Web.Models
{
    public class StartChatViewModel
    {
        public string SessionId { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class ChatMessageViewModel
    {
        public string Text { get; set; }
        public bool IsUser { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class ChatViewModel
    {
        public Guid SessionId { get; set; }
        public List<ChatMessageViewModel> Messages { get; set; } = new();
        public string NewMessage { get; set; }
        public string Status { get; set; }
        public string AssignedAgent { get; set; }
    }
}