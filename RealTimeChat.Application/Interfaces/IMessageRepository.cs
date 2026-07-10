using RealTimeChat.Domain.Entities;

namespace RealTimeChat.Application.Interfaces
{
    public interface IMessageRepository
    {
        Task SaveMessageAsync(Message message);

        Task<IEnumerable<string>> GetMyChatContactsAsync(string myUsername);

        Task<IEnumerable<Message>> GetPrivateChatHistoryAsync(string user1, string user2);
    }
}
