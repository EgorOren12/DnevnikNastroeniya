namespace DnevnikNastroeniya.Models.Api;

/// <summary>
/// Статистика использования токенов, возвращаемая DeepSeek API
/// </summary>
public sealed class ApiUsage
{
    /// <summary>
    /// Количество входных токенов
    /// </summary>
    public int prompt_tokens { get; set; }
    /// <summary>
    /// Количество токенов ответа
    /// </summary>
    public int completion_tokens { get; set; }
    /// <summary>
    /// Общее количество токенов
    /// </summary>
    public int total_tokens { get; set; }
}
