using System;
using System.Linq;
using DnevnikNastroeniya.Data;
using DnevnikNastroeniya.Helpers;
using DnevnikNastroeniya.Models;

namespace DnevnikNastroeniya.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        public Client? Authenticate(string login, string password)
        {
            using var context = new AppDbContext();

            var client = context.Clients
                .FirstOrDefault(c => c.Login == login);

            if (client == null)
                return null;

            string enteredHash = PasswordHelper.HashPassword(password);

            return client.Password == enteredHash ? client : null;
        }

        public void Register(string login, string password, string fio)
        {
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
}