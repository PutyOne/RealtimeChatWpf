using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealTimeChat.Client.Core.Interfaces;
using RealTimeChat.Client.Core.ViewModels;
using RealTimeChat.Client.Infrastructure.SignalR;
using RealTimeChat.Client.WPF.Services;
using RealTimeChat.Client.WPF.Views;
using System.Windows;

namespace RealTimeChat.Client.WPF
{
    public partial class App : Application
    {
        private readonly ServiceProvider _serviceProvider;
        public IConfiguration Configuration { get; }

        public App()
        {
            var builder = new ConfigurationBuilder()
            .SetBasePath(System.IO.Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            Configuration = builder.Build();

            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(ServiceCollection services)
        {
            services.AddSingleton<IConfiguration>(Configuration);
            services.AddSingleton<IChatService, SignalRChatService>();
            services.AddSingleton<IUiDispatcher, WpfDispatcher>();

            services.AddTransient<LoginViewModel>();
            services.AddTransient<LoginWindow>();

            services.AddTransient<ChatViewModel>();
            services.AddTransient<MainWindow>();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
                mainWindow.Show();

                var loginWindow = _serviceProvider.GetRequiredService<LoginWindow>();
                loginWindow.Owner = mainWindow;

                var result = loginWindow.ShowDialog();

                if (result == true && !string.IsNullOrWhiteSpace(loginWindow.LoggedInUsername))
                {
                    mainWindow.Title = $"Real-Time Chat - Prihlásený ako: {loginWindow.LoggedInUsername}";

                    var chatViewModel = (ChatViewModel)mainWindow.DataContext;
                    chatViewModel.SetCurrentUsername(loginWindow.LoggedInUsername);
                }
                else
                {
                    Current.Shutdown();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kritická chyba:\n{ex.Message}", "Chyba", MessageBoxButton.OK, MessageBoxImage.Error);
                Current.Shutdown();
            }
        }
    }
}
