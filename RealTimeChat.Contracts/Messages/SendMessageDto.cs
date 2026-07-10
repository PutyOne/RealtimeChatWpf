
namespace RealTimeChat.Contracts.Messages
{
    public class SendMessageDto
    {
        public string TargetUsername { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
    }
}
