using RealTimeChat.Client.Core.ViewModels;
using System.ComponentModel;
using System.Windows;

namespace RealTimeChat.Client.WPF.Views
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public string? LoggedInUsername { get; private set; }

        public LoginWindow(LoginViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;

            viewModel.OnLoginSuccess = (username) =>
            {
                LoggedInUsername = username;

                DialogResult = true;
            };
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (DialogResult != true)
            {
                e.Cancel = true;
            }

            base.OnClosing(e);
        }
    }
}
