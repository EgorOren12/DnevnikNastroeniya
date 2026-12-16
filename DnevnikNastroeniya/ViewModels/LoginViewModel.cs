using DnevnikNastroeniya.Helpers;
using DnevnikNastroeniya.Services;
using System;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace DnevnikNastroeniya.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly INavigationService _navigationService;
        private readonly IUserPreferencesService _preferencesService;

        private string _login = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isLoading;

        public LoginViewModel(
            IAuthenticationService authenticationService,
            INavigationService navigationService,
            IUserPreferencesService preferencesService)
        {
            _authenticationService = authenticationService;
            _navigationService = navigationService;
            _preferencesService = preferencesService;
            Login = _preferencesService.LoadLastLogin();

            LoginCommand = new RelayCommand(
                _ => LoginUser(),
                _ => !IsLoading);

            OpenRegistrationCommand = new RelayCommand(
                _ => OpenRegistration(),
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


        private void ShowError(string message)
        {
            ErrorMessage = message;
            MessageBox.Show(message, "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void OpenRegistration()
        {
            try
            {
                _navigationService.NavigateToRegistration();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось открыть окно регистрации: " + InputValidator.GetSafeErrorMessage(ex),
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoginUser()
        {
            ErrorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(Login))
            {
                ShowError("Введите логин.");
                return;
            }
            if (string.IsNullOrWhiteSpace(Password))
            {
                ShowError("Введите пароль.");
                return;
            }

            IsLoading = true;

            try
            {
                var client = _authenticationService.Authenticate(Login.Trim(), Password);

                if (client == null)
                {
                    ShowError("Неверный логин или пароль.");
                    return;
                }

                try { _preferencesService.SaveLastLogin(Login.Trim()); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* Не блокируем вход из-за локальных настроек. */ }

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
                ShowError("Не удалось выполнить авторизацию: " +
                    InputValidator.GetSafeErrorMessage(ex));
            }
            finally
            {
                IsLoading = false;
            }
        }
    }

}