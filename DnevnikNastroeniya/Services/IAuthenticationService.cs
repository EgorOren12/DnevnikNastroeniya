using DnevnikNastroeniya.Models;

namespace DnevnikNastroeniya.Services
{
    /// <summary>
    /// Описывает i authentication service в приложении
    /// </summary>
    public interface IAuthenticationService
    {
        /// <summary>
        /// Аунтификация
        /// </summary>
        /// <param name="login">Логин</param>
        /// <param name="password">Пароль</param>
        /// <returns></returns>
        Client? Authenticate(string login, string password);

        /// <summary>
        /// Регистрация
        /// </summary>
        /// <param name="login">Логин</param>
        /// <param name="password">Пароль</param>
        /// <param name="fio">ФИО Пользователя</param>
        void Register(string login, string password, string fio);
    }
}