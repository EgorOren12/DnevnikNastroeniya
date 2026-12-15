
using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using DnevnikNastroeniya.Services;
using DnevnikNastroeniya.ViewModels;
using DnevnikNastroeniya.Windows;

namespace DnevnikNastroeniya
{
    public partial class App : Application
    {
        private ServiceProvider? _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                var services = new ServiceCollection();

                ConfigureServices(services);

                _serviceProvider = services.BuildServiceProvider();

                var navigationService =
                    _serviceProvider.GetRequiredService<INavigationService>();

                navigationService.NavigateToLogin();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Ошибка запуска приложения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Shutdown();
            }
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<IAuthenticationService, AuthenticationService>();
            services.AddSingleton<INavigationService, NavigationService>();

            services.AddTransient<LoginViewModel>();
            services.AddTransient<RegistrationViewModel>();
            services.AddTransient<MainWindowViewModel>();

            services.AddTransient<DnevnikNastroeniya.LoginWindow>();
            services.AddTransient<RegistrationWindow>();
            services.AddTransient<MainWindow>();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}
