using RealTimeChat.Contracts.Messages;

namespace RealTimeChat.Client.Core.Interfaces
{
    public interface IChatService
    {
        Task ConnectAsync(string username);
        Task SendMessageAsync(SendMessageDto message);

        Task GetPrivateHistoryAsync(string targetUsername);

        event Action<ChatMessageDto>? OnMessageReceived;
        event Action<List<string>, List<string>>? OnContactsReceived;
        event Action<List<string>>? OnOnlineUsersUpdated;
        event Action<List<ChatMessageDto>>? OnChatHistoryReceived;
    }
}
