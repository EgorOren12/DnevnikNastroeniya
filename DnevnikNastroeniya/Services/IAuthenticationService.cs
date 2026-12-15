using DnevnikNastroeniya.Models;

namespace DnevnikNastroeniya.Services
{
    public interface IAuthenticationService
    {
        Client? Authenticate(string login, string password);

        void Register(string login, string password, string fio);
    }
}