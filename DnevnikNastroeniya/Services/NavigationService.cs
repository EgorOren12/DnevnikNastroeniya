
using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using DnevnikNastroeniya.ViewModels;
using DnevnikNastroeniya.Windows;

namespace DnevnikNastroeniya.Services
{
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _serviceProvider;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void NavigateToLogin()
        {
            OpenWindow<DnevnikNastroeniya.LoginWindow, LoginViewModel>();
        }

        public void NavigateToRegistration()
        {
            OpenWindow<RegistrationWindow, RegistrationViewModel>();
        }

        public void NavigateToMain()
        {
            OpenWindow<MainWindow, MainWindowViewModel>();
        }

        private void OpenWindow<TWindow, TViewModel>()
            where TWindow : Window
            where TViewModel : class
        {
            var window = _serviceProvider.GetRequiredService<TWindow>();
            var viewModel = _serviceProvider.GetRequiredService<TViewModel>();

            window.DataContext = viewModel;

            var previousWindow = Application.Current.MainWindow;

            Application.Current.MainWindow = window;
            window.Show();

            if (previousWindow != null && previousWindow != window)
                previousWindow.Close();
        }
    }
}
