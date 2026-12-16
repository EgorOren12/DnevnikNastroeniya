using DnevnikNastroeniya.Models;
using System.IO;
using System.Text.Json;

namespace DnevnikNastroeniya.Services;

/// <summary>
/// Сохраняет и восстанавливает пользовательские настройки между запусками приложения
/// </summary>
public sealed class UserPreferencesService : IUserPreferencesService
{
    /// <summary>
    /// Объединяет данные или результаты нескольких операций
    /// </summary>
    private readonly string _directory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DnevnikNastroeniya");
    /// <summary>
    /// Выполняет операцию: new
    /// </summary>
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    /// <summary>
    /// Загружает сохранённые данные
    /// </summary>
    public UserPreferences Load(int clientId)
    {
        if (clientId <= 0) return new UserPreferences();
        try
        {
            var path = GetUserPath(clientId);
            if (!File.Exists(path)) return new UserPreferences();
            return JsonSerializer.Deserialize<UserPreferences>(File.ReadAllText(path)) ?? new UserPreferences();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return new UserPreferences();
        }
    }

    /// <summary>
    /// Сохраняет текущие данные
    /// </summary>
    public void Save(int clientId, UserPreferences preferences)
    {
        if (clientId <= 0) return;
        ArgumentNullException.ThrowIfNull(preferences);
        Directory.CreateDirectory(_directory);
        var path = GetUserPath(clientId);
        var temp = path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(preferences, JsonOptions));
        File.Move(temp, path, true);
    }

    /// <summary>
    /// Выполняет операцию: load last login
    /// </summary>
    public string LoadLastLogin()
    {
        try
        {
            var path = Path.Combine(_directory, "last-login.json");
            return File.Exists(path) ? JsonSerializer.Deserialize<string>(File.ReadAllText(path)) ?? string.Empty : string.Empty;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// Выполняет операцию: save last login
    /// </summary>
    public void SaveLastLogin(string login)
    {
        Directory.CreateDirectory(_directory);
        var path = Path.Combine(_directory, "last-login.json");
        var temp = path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(login ?? string.Empty));
        File.Move(temp, path, true);
    }

    /// <summary>
    /// Возвращает путь к каталогу пользовательских данных
    /// </summary>
    private string GetUserPath(int clientId) => Path.Combine(_directory, $"user-{clientId}.json");
}
