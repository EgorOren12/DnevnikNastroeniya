using System;
using System.Windows.Input;
using DnevnikNastroeniya.Helpers;
using DnevnikNastroeniya.Services;
using System.Windows;

namespace DnevnikNastroeniya.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly INavigationService _navigationService;

        private string _login = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isLoading;

        public LoginViewModel(
            IAuthenticationService authenticationService,
            INavigationService navigationService)
        {
            _authenticationService = authenticationService;
            _navigationService = navigationService;

            LoginCommand = new RelayCommand(
                _ => LoginUser(),
                _ => !IsLoading);

            OpenRegistrationCommand = new RelayCommand(
                _ => _navigationService.NavigateToRegistration(),
                _ => !IsLoading);
        }

        public string Login
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (SetProperty(ref _isLoading, value))
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
            }
        }

        public ICommand LoginCommand { get; }
        public ICommand OpenRegistrationCommand { get; }

        private void LoginUser()
        {
            if (string.IsNullOrWhiteSpace(Login))
            {
                MessageBox.Show(
                    "Введите логин.",
                    "Ошибка авторизации",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show(
                    "Введите пароль.",
                    "Ошибка авторизации",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            IsLoading = true;

            try
            {
                var client = _authenticationService.Authenticate(Login.Trim(), Password);

                if (client == null)
                {
                    MessageBox.Show(
                        "Неверный логин или пароль.",
                        "Ошибка авторизации",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    return;
                }

                AppState.CurrentClientId = client.Id;
                AppState.CurrentUserName = client.FIO;

                MessageBox.Show(
                    $"Добро пожаловать, {client.FIO}!",
                    "Авторизация успешна",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                _navigationService.NavigateToMain();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось выполнить авторизацию.\n\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}