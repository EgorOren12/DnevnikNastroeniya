using DnevnikNastroeniya.Models;

namespace DnevnikNastroeniya.Services;

/// <summary>Контракт локального хранения пользовательских настроек.</summary>
public interface IUserPreferencesService
{
    UserPreferences Load(int clientId);
    void Save(int clientId, UserPreferences preferences);
    string LoadLastLogin();
    void SaveLastLogin(string login);
}
