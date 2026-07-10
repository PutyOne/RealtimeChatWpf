using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace RealTimeChat.Client.Core.Models
{
    public class ContactItem : INotifyPropertyChanged
    {
        private int _unreadCount;

        public string Username { get; set; } = string.Empty;

        public int UnreadCount
        {
            get => _unreadCount;
            set
            {
                _unreadCount = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
