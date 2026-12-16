
using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using DnevnikNastroeniya.ViewModels;
using DnevnikNastroeniya.Windows;

namespace DnevnikNastroeniya.Services
{
    /// <summary>
    /// Открывает окна приложения и управляет переходами между ними
    /// </summary>
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Открывает окна приложения и управляет переходами между ними
        /// </summary>
        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Выполняет операцию: navigate to login
        /// </summary>
        public void NavigateToLogin()
        {
            OpenWindow<DnevnikNastroeniya.LoginWindow, LoginViewModel>();
        }

        /// <summary>
        /// Выполняет операцию: navigate to registration
        /// </summary>
        public void NavigateToRegistration()
        {
            OpenWindow<RegistrationWindow, RegistrationViewModel>();
        }

        /// <summary>
        /// Выполняет операцию: navigate to main
        /// </summary>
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
        /// <summary>
        /// Показывает окно «О программе» поверх главного окна
        /// </summary>
        public void ShowAbout()
        {
            var window = _serviceProvider.GetRequiredService<AboutWindow>();
            window.Owner = Application.Current.MainWindow;
            window.ShowDialog();
        }
    }
}
