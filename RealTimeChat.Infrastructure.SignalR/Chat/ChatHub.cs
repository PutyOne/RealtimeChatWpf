using Microsoft.AspNetCore.SignalR;
using RealTimeChat.Application.Interfaces;
using RealTimeChat.Contracts.Messages;
using RealTimeChat.Domain.Entities;
using System.Collections.Concurrent;

namespace RealTimeChat.Infrastructure.SignalR.Chat
{
    public class ChatHub : Hub
    {
        private static readonly ConcurrentDictionary<string, (Guid Id, string Username)> _onlineUsers = new();

        private readonly IMessageRepository _messageRepository;
        private readonly IUserRepository _userRepository;

        public ChatHub(IMessageRepository messageRepository, 
                       IUserRepository userRepository)
        {
            _messageRepository = messageRepository;
            _userRepository = userRepository;
        }

        public async Task RegisterUser(string username)
        {
            var user = await _userRepository.GetOrCreateUserAsync(username);
            _onlineUsers.TryAdd(Context.ConnectionId, (user.Id, user.Username));

            var pastContacts = await _messageRepository.GetMyChatContactsAsync(username);

            var onlineUsersList = _onlineUsers.Values
                .Select(v => v.Username)
                .Where(u => u != username)
                .Distinct()
                .ToList();

            await Clients.Caller.SendAsync("ReceiveContacts", pastContacts, onlineUsersList);

            var systemMessage = new ChatMessageDto
            {
                SenderUsername = username,
                Content = $"Používateľ {username} sa pripojil k chatu.",
                SentAt = DateTime.UtcNow,
                IsSystemMessage = true
            };
            await Clients.Others.SendAsync("ReceiveMessage", systemMessage);

            await BroadcastOnlineUsersToAll();
        }

        public async Task GetPrivateHistory(string targetUsername)
        {
            if (_onlineUsers.TryGetValue(Context.ConnectionId, out var me))
            {
                var history = await _messageRepository.GetPrivateChatHistoryAsync(me.Username, targetUsername);

                var historyDtos = history.Select(msg => new ChatMessageDto
                {
                    SenderUsername = msg.Sender.Username,
                    Content = msg.Content,
                    SentAt = msg.SentAt,
                    IsSystemMessage = false
                }).ToList();

                await Clients.Caller.SendAsync("ReceiveChatHistory", historyDtos);
            }
        }

        public async Task SendMessage(SendMessageDto messageDto)
        {
            if (!_onlineUsers.TryGetValue(Context.ConnectionId, out var sender))
                throw new HubException("Neprihlásený používateľ nemôže posielať správy.");

            if (string.IsNullOrWhiteSpace(messageDto.TargetUsername))
                throw new HubException("Musíte vybrať používateľa, ktorému chcete správu poslať.");

            var receiver = await _userRepository.GetUserByUsernameAsync(messageDto.TargetUsername);
            if (receiver == null)
                throw new HubException($"Cieľový používateľ '{messageDto.TargetUsername}' neexistuje.");

            var messageEntity = new Message(sender.Id, receiver.Id, messageDto.Content);
            await _messageRepository.SaveMessageAsync(messageEntity);

            var responseDto = new ChatMessageDto
            {
                SenderUsername = sender.Username,
                Content = messageDto.Content,
                SentAt = messageEntity.SentAt,
                IsSystemMessage = false
            };

            var targetConnection = _onlineUsers.FirstOrDefault(x => x.Value.Username == messageDto.TargetUsername).Key;
            if (targetConnection != null)
                await Clients.Client(targetConnection).SendAsync("ReceiveMessage", responseDto);

            await Clients.Client(Context.ConnectionId).SendAsync("ReceiveMessage", responseDto);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            if (_onlineUsers.TryRemove(Context.ConnectionId, out var user))
            {
                var systemMessage = new ChatMessageDto
                {
                    SenderUsername = user.Username, 
                    Content = $"Používateľ {user.Username} sa odpojil.",
                    SentAt = DateTime.UtcNow,
                    IsSystemMessage = true
                };

                await Clients.All.SendAsync("ReceiveMessage", systemMessage);

                await BroadcastOnlineUsersToAll();
            }

            await base.OnDisconnectedAsync(exception);
        }

        private async Task BroadcastOnlineUsersToAll()
        {
            var onlineUsersList = _onlineUsers.Values.Select(v => v.Username).Distinct().ToList();
            
            await Clients.All.SendAsync("UpdateOnlineUsers", onlineUsersList);
        }
    }
}
