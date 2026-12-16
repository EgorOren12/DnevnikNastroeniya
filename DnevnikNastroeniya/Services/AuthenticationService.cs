using DnevnikNastroeniya.Data;
using DnevnikNastroeniya.Helpers;
using DnevnikNastroeniya.Models;
using DnevnikNastroeniya.Services;

/// <summary>
/// Регистрирует пользователей и проверяет их учётные данные при входе
/// </summary>
public class AuthenticationService : IAuthenticationService
{
    /// <summary>
    /// Аунтефикация
    /// </summary>
    public Client? Authenticate(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("Логин не указан.", nameof(login));
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Пароль не указан.", nameof(password));

        using var context = new AppDbContext();

        var client = context.Clients
            .FirstOrDefault(c => c.Login == login);

        if (client == null)
            return null;

        string enteredHash = PasswordHelper.HashPassword(password);

        return client.Password == enteredHash ? client : null;
    }

    /// <summary>
    /// Регстрация
    /// </summary>
    public void Register(string login, string password, string fio)
    {
        string validationError = InputValidator.ValidateAccount(login, password, fio);
        if (!string.IsNullOrEmpty(validationError))
            throw new ArgumentException(validationError);

        login = login.Trim();
        fio = fio.Trim();

        using var context = new AppDbContext();

        bool userExists = context.Clients
            .Any(c => c.Login == login);

        if (userExists)
        {
            throw new InvalidOperationException(
                "Пользователь с таким логином уже существует.");
        }

        var newClient = new Client
        {
            Login = login,
            Password = PasswordHelper.HashPassword(password),
            FIO = fio,
            DateOfCreate = DateTime.Now
        };

        context.Clients.Add(newClient);
        context.SaveChanges();
    }
}