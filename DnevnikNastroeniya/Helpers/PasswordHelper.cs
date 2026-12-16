using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace DnevnikNastroeniya.Helpers
{
    /// <summary>
    /// Предоставляет свойства для безопасной работы с паролем в привязках WPF
    /// </summary>
    public static class PasswordHelper
    {
        /// <summary>
        /// Преобразует пароль в хеш для безопасного хранения
        /// </summary>
        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}
