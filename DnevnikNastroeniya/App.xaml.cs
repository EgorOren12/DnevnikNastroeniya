
using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using DnevnikNastroeniya.Services;
using DnevnikNastroeniya.ViewModels;
using DnevnikNastroeniya.Windows;
using DnevnikNastroeniya.Data;
using Microsoft.EntityFrameworkCore;

namespace DnevnikNastroeniya
{
    public partial class App : Application
    {
        private ServiceProvider? _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using (var context = new AppDbContext())
            {
                context.Database.EnsureCreated();
            }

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
            services.AddSingleton<IUserPreferencesService, UserPreferencesService>();
            services.AddTransient<IRecordService, RecordService>();
            services.AddTransient<IStatisticsService, StatisticsService>();
            services.AddTransient<IReferenceDataService, ReferenceDataService>();
            services.AddTransient<IForecastStrategy, NeuralForecastService>();
            services.AddTransient<IForecastService, ForecastService>();

            services.AddTransient<LoginViewModel>();
            services.AddTransient<RegistrationViewModel>();
            services.AddTransient<MainWindowViewModel>();
            services.AddTransient<AboutViewModel>();

            services.AddTransient<DnevnikNastroeniya.LoginWindow>();
            services.AddTransient<RegistrationWindow>();
            services.AddTransient<MainWindow>();
            services.AddTransient<AboutWindow>();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}
