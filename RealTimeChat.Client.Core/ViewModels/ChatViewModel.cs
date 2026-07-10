using RealTimeChat.Client.Core.Commands;
using RealTimeChat.Client.Core.Interfaces;
using RealTimeChat.Contracts.Messages;
using System.Collections.ObjectModel;
using System.Windows.Input;
using RealTimeChat.Client.Core.Models;

namespace RealTimeChat.Client.Core.ViewModels
{
    public class ChatViewModel : BaseViewModel, IDisposable
    {
        private readonly IChatService _chatService;
        private readonly IUiDispatcher _dispatcher;
        private string _currentUsername = string.Empty;

        public ObservableCollection<DisplayMessage> Messages { get; } = new();
        public ObservableCollection<string> OnlineUsers { get; } = new();
        public ObservableCollection<ContactItem> PastContacts { get; } = new();

        private string _newMessage = string.Empty;
        private string? _selectedContact;

        private bool _isSelectedContactOnline;
        public bool IsSelectedContactOnline
        {
            get => _isSelectedContactOnline;
            set { _isSelectedContactOnline = value; OnPropertyChanged(); }
        }

        public bool HasSelectedContact => !string.IsNullOrWhiteSpace(SelectedContact);
        public string NewMessage
        {
            get => _newMessage;
            set { _newMessage = value; OnPropertyChanged(); }
        }

        public string? SelectedContact
        {
            get => _selectedContact;
            set
            {
                if (value == null || _selectedContact == value) return;

                _selectedContact = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(HasSelectedContact));

                IsSelectedContactOnline = OnlineUsers.Contains(_selectedContact);

                Messages.Clear();
                if (!string.IsNullOrWhiteSpace(_selectedContact))
                {
                    var contact = PastContacts.FirstOrDefault(c => c.Username == _selectedContact);
                    if (contact != null) contact.UnreadCount = 0;

                    Task.Run(async () => await _chatService.GetPrivateHistoryAsync(_selectedContact));
                }
            }
        }

        public ICommand SendCommand { get; }

        public ChatViewModel(IChatService chatService, IUiDispatcher dispatcher)
        {
            _chatService = chatService;
            _dispatcher = dispatcher;
            SendCommand = new ReplayCommand(ExecuteSendMessage);

            _chatService.OnMessageReceived += HandleMessageReceived;
            _chatService.OnContactsReceived += HandleContactsReceived;
            _chatService.OnOnlineUsersUpdated += HandleOnlineUsersUpdated;
            _chatService.OnChatHistoryReceived += HandleChatHistoryReceived;
        }

        public void Dispose()
        {
            _chatService.OnMessageReceived -= HandleMessageReceived;
            _chatService.OnContactsReceived -= HandleContactsReceived;
            _chatService.OnOnlineUsersUpdated -= HandleOnlineUsersUpdated;
            _chatService.OnChatHistoryReceived -= HandleChatHistoryReceived;
        }

        public void SetCurrentUsername(string username)
        {
            _currentUsername = username;
        }

        private async void ExecuteSendMessage()
        {
            if (string.IsNullOrWhiteSpace(NewMessage) || string.IsNullOrWhiteSpace(SelectedContact)) return;

            var dto = new SendMessageDto
            {
                TargetUsername = SelectedContact,
                Content = NewMessage
            };

            await _chatService.SendMessageAsync(dto);
            NewMessage = string.Empty;
        }

        private void HandleMessageReceived(ChatMessageDto messageDto)
        {
            _dispatcher.Invoke(() =>
            {
                if (messageDto.IsSystemMessage)
                {
                    if (messageDto.SenderUsername == SelectedContact)
                    {
                        Messages.Add(new DisplayMessage
                        {
                            Content = messageDto.Content,
                            IsSystemMessage = true
                        });
                    }

                    return;
                }

                bool isMyMessage = messageDto.SenderUsername == _currentUsername;
                bool isCurrentChat = messageDto.SenderUsername == SelectedContact;

                if (isMyMessage || isCurrentChat)
                {
                    Messages.Add(new DisplayMessage
                    {
                        Sender = messageDto.SenderUsername,
                        Content = messageDto.Content,
                        Time = messageDto.SentAt.ToLocalTime().ToString("HH:mm"),
                        IsMyMessage = isMyMessage,
                        IsSystemMessage = false
                    });
                }

                if (!isMyMessage)
                {
                    var contact = PastContacts.FirstOrDefault(c => c.Username == messageDto.SenderUsername);

                    if (contact == null)
                    {
                        contact = new ContactItem
                        {
                            Username = messageDto.SenderUsername,
                            UnreadCount = isCurrentChat ? 0 : 1
                        };
                        PastContacts.Insert(0, contact);
                    }
                    else if (!isCurrentChat)
                    {
                        contact.UnreadCount++;
                    }
                }
            });
        }

        private void HandleContactsReceived(List<string> contacts, List<string> onlineUsers)
        {
            _dispatcher.Invoke(() =>
            {
                PastContacts.Clear();

                foreach (var c in contacts)
                    PastContacts.Add(new ContactItem { Username = c });

                OnlineUsers.Clear();

                foreach (var u in onlineUsers)
                    OnlineUsers.Add(u);
            });
        }

        private void HandleOnlineUsersUpdated(List<string> onlineUsers)
        {
            _dispatcher.Invoke(() =>
            {
                var filtered = onlineUsers.Where(u => u != _currentUsername).ToList();

                var toRemove = OnlineUsers.Where(u => !filtered.Contains(u)).ToList();

                foreach (var u in toRemove)
                    OnlineUsers.Remove(u);

                foreach (var u in filtered)
                {
                    if (!OnlineUsers.Contains(u))
                        OnlineUsers.Add(u);
                }

                if (!string.IsNullOrWhiteSpace(SelectedContact))
                {
                    IsSelectedContactOnline = OnlineUsers.Contains(SelectedContact);
                }
            });
        }

        private void HandleChatHistoryReceived(List<ChatMessageDto> history)
        {
            _dispatcher.Invoke(() =>
            {
                Messages.Clear();
                foreach (var msg in history)
                {
                    Messages.Add(new DisplayMessage
                    {
                        Sender = msg.SenderUsername,
                        Content = msg.Content,
                        Time = msg.SentAt.ToLocalTime().ToString("HH:mm"),
                        IsMyMessage = msg.SenderUsername == _currentUsername,
                        IsSystemMessage = false
                    });
                }
            });
        }
    }
}
