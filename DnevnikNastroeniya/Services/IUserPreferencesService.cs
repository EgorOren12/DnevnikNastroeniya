using DnevnikNastroeniya.Models;

namespace DnevnikNastroeniya.Services;

/// <summary>
/// Описывает i user preferences service в приложении
/// </summary>
public interface IUserPreferencesService
{
    /// <summary>
    /// Загружает сохранённые данные
    /// </summary>
    UserPreferences Load(int clientId);
    /// <summary>
    /// Сохраняет текущие данные
    /// </summary>
    void Save(int clientId, UserPreferences preferences);
    /// <summary>
    /// Выполняет операцию: load last login
    /// </summary>
    string LoadLastLogin();
    /// <summary>
    /// Выполняет операцию: save last login
    /// </summary>
    void SaveLastLogin(string login);
}
