using RealTimeChat.Client.Core.Commands;
using RealTimeChat.Client.Core.Interfaces;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace RealTimeChat.Client.Core.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly IChatService _chatService;
        private string _username = string.Empty;
        private string _errorMessage = string.Empty;

        private bool _isBusy;

        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public ICommand LoginCommand { get; }
        public Action<string>? OnLoginSuccess { get; set; }

        public LoginViewModel(IChatService chatService)
        {
            _chatService = chatService ?? throw new ArgumentNullException(nameof(chatService));
            LoginCommand = new ReplayCommand(ExecuteLoginAsync);
        }

        private async void ExecuteLoginAsync()
        {
            if (_isBusy) 
                return;

            if (string.IsNullOrWhiteSpace(Username))
                return;

            _isBusy = true;
            ErrorMessage = string.Empty; 

            try
            {
                await _chatService.ConnectAsync(Username);

                OnLoginSuccess?.Invoke(Username);
            }
            catch (Exception)
            {
                ErrorMessage = "Nepodarilo sa pripojiť k serveru. Uisti sa, že API beží.";
            }
            finally
            {
                _isBusy = false;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
