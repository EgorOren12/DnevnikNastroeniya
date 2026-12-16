using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace DnevnikNastroeniya.Helpers
{
    /// <summary>
    /// Проверяет введённые пользователем данные перед выполнением операций
    /// </summary>
    public static class InputValidator
    {
        public static string ValidateAccount(string login, string password, string fio)
        {
            if (string.IsNullOrWhiteSpace(login)) return "Введите логин.";
            if (login.Trim().Length < 3 || login.Trim().Length > 50)
                return "Логин должен содержать от 3 до 50 символов.";
            if (!Regex.IsMatch(login.Trim(), @"^[\p{L}\p{N}_.-]+$"))
                return "Логин может содержать только буквы, цифры и символы . _ - .";
            if (string.IsNullOrWhiteSpace(password)) return "Введите пароль.";
            if (password.Length < 8 || password.Length > 128)
                return "Пароль должен содержать от 8 до 128 символов.";
            if (string.IsNullOrWhiteSpace(fio)) return "Введите ФИО.";
            if (fio.Trim().Length < 2 || fio.Trim().Length > 150)
                return "ФИО должно содержать от 2 до 150 символов.";
            return string.Empty;
        }

        /// <summary>
        /// Преобразует техническую ошибку в понятное пользователю сообщение
        /// </summary>
        public static string GetSafeErrorMessage(Exception exception)
        {
            if (exception is ArgumentException || exception is InvalidOperationException)
                return exception.Message;
            if (exception is Microsoft.EntityFrameworkCore.DbUpdateException)
                return "Не удалось сохранить данные. Проверьте корректность введённых значений и доступность базы данных.";
            var typeName = exception.GetType().FullName ?? string.Empty;
            if (typeName.Contains("SqlException", StringComparison.OrdinalIgnoreCase))
                return "Не удалось выполнить операцию с базой данных. Проверьте подключение и повторите попытку.";
            if (exception is TimeoutException)
                return "Время ожидания операции истекло. Повторите попытку.";
            return "Произошла непредвиденная ошибка. Операция не выполнена; попробуйте ещё раз.";
        }
    }

}
