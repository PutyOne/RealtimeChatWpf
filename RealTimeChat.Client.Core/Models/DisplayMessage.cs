namespace RealTimeChat.Client.Core.Models
{
    public class DisplayMessage
    {
        public string? Sender { get; set; }
        public required string Content { get; set; }
        public string? Time { get; set; }

        public bool IsMyMessage { get; set; }

        public bool IsSystemMessage { get; set; }
    }
}
