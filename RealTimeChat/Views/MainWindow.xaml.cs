using RealTimeChat.Client.Core.ViewModels;
using System.Collections.Specialized;
using System.Windows;

namespace RealTimeChat
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(ChatViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;

            ((INotifyCollectionChanged)ChatListBox.Items).CollectionChanged += ChatListBox_CollectionChanged;
        }

        private void ChatListBox_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                ScrollToBottom();
            }
        }

        private void ScrollToBottom()
        {
            if (ChatListBox.Items.Count > 0)
            {
                var lastItem = ChatListBox.Items[ChatListBox.Items.Count - 1];
                ChatListBox.ScrollIntoView(lastItem);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            if (DataContext is IDisposable disposableViewModel)
            {
                disposableViewModel.Dispose();
            }

            base.OnClosed(e);
        }
    }
}