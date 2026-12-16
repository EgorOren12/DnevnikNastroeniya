using DnevnikNastroeniya.Models;
using System.IO;
using System.Text.Json;

namespace DnevnikNastroeniya.Services;

public sealed class UserPreferencesService : IUserPreferencesService
{
    private readonly string _directory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DnevnikNastroeniya");
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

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

    public void SaveLastLogin(string login)
    {
        Directory.CreateDirectory(_directory);
        var path = Path.Combine(_directory, "last-login.json");
        var temp = path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(login ?? string.Empty));
        File.Move(temp, path, true);
    }

    private string GetUserPath(int clientId) => Path.Combine(_directory, $"user-{clientId}.json");
}
