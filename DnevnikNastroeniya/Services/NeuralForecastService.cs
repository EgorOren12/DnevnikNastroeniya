using DnevnikNastroeniya.Data;
using DnevnikNastroeniya.Models;
using DnevnikNastroeniya.Models.Api;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace DnevnikNastroeniya.Services;

/// <summary>
/// Отправляет дневниковые данные в DeepSeek и сохраняет полученный прогноз
/// </summary>
public class NeuralForecastService : IForecastStrategy, IDisposable
{
    private readonly AppDbContext _context;
    private readonly HttpClient _httpClient;
    private readonly string _apiKey = "sk-0b3b742bfe334abb89dd2dadb483cf61";
    /// <summary>
    /// Выполняет операцию: new
    /// </summary>
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    /// <summary>
    /// Отправляет дневниковые данные в DeepSeek и 
    /// сохраняет полученный прогноз
    /// </summary>
    public NeuralForecastService()
    {
        _context = new AppDbContext();
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(90) };
        _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _apiKey);
    }

    /// <summary>
    /// Отправляет записи пользователя в DeepSeek, 
    /// получает прогноз и сохраняет его в базе данных
    /// </summary>
    /// <param name="clientId">Идентификатор пользователя</param>
    /// <returns>Сохранённый прогноз на следующий день</returns>
    public async Task<Forecast> GenerateForecastAsync(int clientId)
    {
        if (clientId <= 0) throw new ArgumentOutOfRangeException(nameof(clientId));
        var records = _context.Records.Where(r => r.IdClient == clientId).OrderByDescending(r => r.CreationDate).Take(10).ToList();
        if (records.Count == 0) throw new InvalidOperationException("Нет записей для анализа. Сначала добавьте записи о настроении.");
        var prompt = new StringBuilder("Проанализируй дневниковые записи и составь осторожный прогноз настроения на завтра. Это не медицинский диагноз. Ответь строго JSON: { \"forecast\": \"текст прогноза\", \"confidence\": \"высокая/средняя/низкая\", \"state\": \"краткое состояние\" }.\nЗаписи:\n");
        foreach (var r in records) prompt.AppendLine($"- Дата: {r.CreationDate:dd.MM.yyyy}, настроение: {r.Mood_Level}/10, комментарий: {r.Comment}");
        var requestData = new DeepSeekRequest();
        requestData.messages.Add(new ApiMessage { role = "user", content = prompt.ToString() });
        using var content = new StringContent(JsonSerializer.Serialize(requestData), Encoding.UTF8, "application/json");
        using var response = await _httpClient.PostAsync("https://api.deepseek.com/chat/completions", content).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        if (!response.IsSuccessStatusCode) throw new HttpRequestException($"DeepSeek API вернул ошибку {(int)response.StatusCode} ({response.ReasonPhrase}).");
        DeepSeekResponse? result;
        try { result = JsonSerializer.Deserialize<DeepSeekResponse>(body, JsonOptions); }
        catch (JsonException ex) { throw new InvalidOperationException("DeepSeek вернул ответ в неизвестном формате.", ex); }
        if (result?.usage != null) SaveUsage(result.usage);
        var aiText = result?.choices?.FirstOrDefault()?.message?.content;
        if (string.IsNullOrWhiteSpace(aiText)) throw new InvalidOperationException("DeepSeek не вернул текст прогноза.");
        aiText = aiText.Replace("```json", "", StringComparison.OrdinalIgnoreCase).Replace("```", "").Trim();
        using var document = JsonDocument.Parse(aiText);
        var root = document.RootElement;
        var forecast = ReadRequiredString(root, "forecast");
        var confidence = ReadRequiredString(root, "confidence");
        var state = ReadRequiredString(root, "state");
        var saved = new Forecast { Target_Date = DateTime.Now.AddDays(1), Mood_Forecast = forecast, Confidence = confidence, State = state, CreationDate = DateTime.Now, IdNote = records.First().Id };
        _context.Forecasts.Add(saved);
        await _context.SaveChangesAsync().ConfigureAwait(false);
        return saved;
    }

    /// <summary>
    /// Выполняет операцию: read required string
    /// </summary>
    private static string ReadRequiredString(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var item) || item.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(item.GetString()))
            throw new InvalidOperationException($"В ответе DeepSeek отсутствует корректное поле '{name}'.");
        return item.GetString()!.Trim();
    }

    /// <summary>
    /// Выполняет операцию: save usage
    /// </summary>
    private static void SaveUsage(ApiUsage usage)
    {
        try { var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DnevnikNastroeniya"); Directory.CreateDirectory(dir); File.AppendAllText(Path.Combine(dir, "deepseek-usage.log"), $"{DateTimeOffset.Now:O}; prompt={usage.prompt_tokens}; completion={usage.completion_tokens}; total={usage.total_tokens}{Environment.NewLine}"); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    /// <summary>
    /// Освобождает ресурсы, занятые объектом
    /// </summary>
    public void Dispose() { _httpClient.Dispose(); _context.Dispose(); }
}
