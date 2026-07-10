namespace RealTimeChat.Contracts.Messages
{
    public class ChatMessageDto
    {
        public string SenderUsername { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime SentAt { get; set; }

        public bool IsSystemMessage { get; set; }
    }
}
