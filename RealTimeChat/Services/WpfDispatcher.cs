using RealTimeChat.Client.Core.Interfaces;
using System.Windows;

namespace RealTimeChat.Client.WPF.Services
{
    public class WpfDispatcher : IUiDispatcher
    {
        public void Invoke(Action action)
        {
            Application.Current.Dispatcher.Invoke(action);
        }
    }
}
