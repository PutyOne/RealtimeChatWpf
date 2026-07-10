using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Configuration;
using RealTimeChat.Client.Core.Interfaces;
using RealTimeChat.Contracts.Messages;

namespace RealTimeChat.Client.Infrastructure.SignalR
{
    public class SignalRChatService : IChatService
    {
        private readonly HubConnection _hubConnection;

        public event Action<ChatMessageDto>? OnMessageReceived;
        public event Action<List<string>, List<string>>? OnContactsReceived;
        public event Action<List<string>>? OnOnlineUsersUpdated;
        public event Action<List<ChatMessageDto>>? OnChatHistoryReceived;

        private const string _REGISTER_USER = "RegisterUser";
        private const string _SEND_MESSAGE = "SendMessage";
        private const string _GET_PRIVATE_HISTORY = "GetPrivateHistory";

        private const string RECEIVE_MESSAGE = "ReceiveMessage";
        private const string RECEIVE_CONTACTS = "ReceiveContacts";
        private const string UPDATE_ONLINE_USERS = "UpdateOnlineUsers";
        private const string RECEIVE_CHAT_HISTORY = "ReceiveChatHistory";

        public SignalRChatService(IConfiguration configuration)
        {
            var hubUrl = configuration.GetSection("ConnectionStrings")["SignalRHubUrl"];

            _hubConnection = new HubConnectionBuilder()
                .WithUrl(hubUrl!)
                .WithAutomaticReconnect()
                .Build();

            _hubConnection.On<ChatMessageDto>(RECEIVE_MESSAGE, (messageDto) =>
                OnMessageReceived?.Invoke(messageDto));

            _hubConnection.On<List<string>, List<string>>(RECEIVE_CONTACTS, (contacts, onlineUsers) =>
                OnContactsReceived?.Invoke(contacts, onlineUsers));

            _hubConnection.On<List<string>>(UPDATE_ONLINE_USERS, (onlineUsers) =>
                OnOnlineUsersUpdated?.Invoke(onlineUsers));

            _hubConnection.On<List<ChatMessageDto>>(RECEIVE_CHAT_HISTORY, (history) =>
                OnChatHistoryReceived?.Invoke(history));
        }

        public async Task ConnectAsync(string username)
        {
            await _hubConnection.StartAsync();

            await _hubConnection.InvokeAsync(_REGISTER_USER, username);
        }

        public async Task SendMessageAsync(SendMessageDto message)
        {
            if (_hubConnection.State == HubConnectionState.Connected)
            {
                await _hubConnection.SendAsync(_SEND_MESSAGE, message);
            }
        }

        public async Task GetPrivateHistoryAsync(string targetUsername)
        {
            if (_hubConnection.State == HubConnectionState.Connected)
            {
                await _hubConnection.SendAsync(_GET_PRIVATE_HISTORY, targetUsername);
            }
        }
    }
}
