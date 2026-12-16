using System;
using System.Windows.Input;
using DnevnikNastroeniya.Helpers;
using DnevnikNastroeniya.Services;
using System.Windows;

namespace DnevnikNastroeniya.ViewModels
{
    /// <summary>
    /// Проверяет данные регистрации и создаёт новую учётную запись
    /// </summary>
    public class RegistrationViewModel : ViewModelBase
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly INavigationService _navigationService;

        private string _login = string.Empty;
        private string _password = string.Empty;
        private string _repeatPassword = string.Empty;
        private string _fio = string.Empty;
        private string _errorMessage = string.Empty;
        private string _statusMessage = string.Empty;
        private bool _isLoading;

        /// <summary>
        /// Проверяет данные регистрации и создаёт новую учётную запись
        /// </summary>
        public RegistrationViewModel(
            IAuthenticationService authenticationService,
            INavigationService navigationService)
        {
            _authenticationService = authenticationService;
            _navigationService = navigationService;

            RegisterCommand = new RelayCommand(
                _ => RegisterUser(),
                _ => !IsLoading);

            BackToLoginCommand = new RelayCommand(
                _ => _navigationService.NavigateToLogin(),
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

        public string RepeatPassword
        {
            get => _repeatPassword;
            set => SetProperty(ref _repeatPassword, value);
        }

        public string FIO
        {
            get => _fio;
            set => SetProperty(ref _fio, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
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

        public ICommand RegisterCommand { get; }
        public ICommand BackToLoginCommand { get; }

        /// <summary>
        /// Проверяет регистрационные данные и создаёт учётную запись
        /// </summary>
        private void RegisterUser()
        {
            ErrorMessage = string.Empty;
            StatusMessage = string.Empty;

            string validationError = InputValidator.ValidateAccount(Login, Password, FIO);
            if (!string.IsNullOrEmpty(validationError))
            {
                ErrorMessage = validationError;
                return;
            }

            if (string.IsNullOrWhiteSpace(RepeatPassword))
            {
                ErrorMessage = "Повторите пароль.";
                return;
            }

            if (Password != RepeatPassword)
            {
                ErrorMessage = "Введённые пароли не совпадают.";
                return;
            }

            IsLoading = true;

            try
            {
                _authenticationService.Register(Login.Trim(), Password, FIO.Trim());

                MessageBox.Show(
                    "Регистрация успешно завершена! Теперь вы можете войти в аккаунт.",
                    "Регистрация успешна",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                _navigationService.NavigateToLogin();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Не удалось зарегистрировать пользователя: " +
                    InputValidator.GetSafeErrorMessage(ex);
            }
            finally
            {
                IsLoading = false;
            }
        }
    }

}
