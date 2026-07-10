namespace RealTimeChat.Domain.Entities
{
    public class Message
    {
        public Guid Id { get; private set; }
        public Guid SenderId { get; private set; }
        public Guid ReceiverId { get; private set; }

        public string Content { get; private set; }
        public DateTime SentAt { get; private set; }

        public User Sender { get; private set; } = null!;
        public User Receiver { get; private set; } = null!;

        public Message(Guid senderId, Guid receiverId, string content)
        {
            if (senderId == Guid.Empty) throw new ArgumentException($"Invalid argument value, {nameof(senderId)}");
            if (receiverId == Guid.Empty) throw new ArgumentException($"$Invalid argument value, {nameof(receiverId)}");
            if (string.IsNullOrWhiteSpace(content)) throw new ArgumentException($"$Invalid argument value, {nameof(content)}");

            Id = Guid.NewGuid();
            SenderId = senderId;
            ReceiverId = receiverId;
            Content = content;
            SentAt = DateTime.UtcNow;
        }


        // for EF, ORM need empty param ctor
        protected Message()
        {
            Content = null!;
        }
    }
}
