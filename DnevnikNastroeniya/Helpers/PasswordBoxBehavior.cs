
using System.Windows;
using System.Windows.Controls;

namespace DnevnikNastroeniya.Helpers
{
    /// <summary>
    /// Связывает содержимое PasswordBox с ViewModel
    /// </summary>
    public static class PasswordBoxBehavior
    {
        public static readonly DependencyProperty BoundPasswordProperty =
            DependencyProperty.RegisterAttached(
                "BoundPassword",
                typeof(string),
                typeof(PasswordBoxBehavior),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnBoundPasswordChanged));

        private static readonly DependencyProperty UpdatingPasswordProperty =
            DependencyProperty.RegisterAttached(
                "UpdatingPassword",
                typeof(bool),
                typeof(PasswordBoxBehavior),
                new PropertyMetadata(false));

        /// <summary>
        /// Получает пароль, связанный с элементом управления
        /// </summary>
        public static string GetBoundPassword(DependencyObject obj)
        {
            return (string?)obj.GetValue(BoundPasswordProperty) ?? string.Empty;
        }

        /// <summary>
        /// Обновляет пароль, связанный с элементом управления
        /// </summary>
        public static void SetBoundPassword(DependencyObject obj, string value)
        {
            obj.SetValue(BoundPasswordProperty, value);
        }

        /// <summary>
        /// Возвращает пароль, который сейчас вводится пользователем
        /// </summary>
        private static bool GetUpdatingPassword(DependencyObject obj)
        {
            return (bool)obj.GetValue(UpdatingPasswordProperty);
        }

        /// <summary>
        /// Сохраняет введённый пароль в привязанном свойстве
        /// </summary>
        private static void SetUpdatingPassword(DependencyObject obj, bool value)
        {
            obj.SetValue(UpdatingPasswordProperty, value);
        }

        /// <summary>
        /// Обновляет привязанный пароль при изменении значения PasswordBox
        /// </summary>
        private static void OnBoundPasswordChanged(
            DependencyObject dependencyObject,
            DependencyPropertyChangedEventArgs e)
        {
            if (dependencyObject is not PasswordBox passwordBox)
                return;

            passwordBox.PasswordChanged -= PasswordBox_PasswordChanged;

            if (!GetUpdatingPassword(passwordBox))
            {
                string newPassword = e.NewValue?.ToString() ?? string.Empty;

                if (passwordBox.Password != newPassword)
                    passwordBox.Password = newPassword;
            }

            passwordBox.PasswordChanged += PasswordBox_PasswordChanged;
        }

        /// <summary>
        /// Передаёт новое значение пароля из PasswordBox в связанное свойство
        /// </summary>
        private static void PasswordBox_PasswordChanged(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not PasswordBox passwordBox)
                return;

            SetUpdatingPassword(passwordBox, true);

            SetBoundPassword(passwordBox, passwordBox.Password);

            SetUpdatingPassword(passwordBox, false);
        }
    }
}
