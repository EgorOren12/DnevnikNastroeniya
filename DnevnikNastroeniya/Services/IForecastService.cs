using DnevnikNastroeniya.Models;

namespace DnevnikNastroeniya.Services;

/// <summary>
/// Контракт доступа к прогнозам настроения
/// </summary>
public interface IForecastService
{
    /// <summary>
    /// Возвращает последний прогноз пользователя
    /// </summary>
    /// <param name="clientId">ID пользователя</param>
    /// <returns>Последний прогноз пользователя</returns>
    Forecast? GetLatest(int clientId);

    /// <summary>
    /// Запускает создание прогноза через выбранную стратегию
    /// </summary>
    /// <param name="clientId">ID пользователя</param>
    /// <returns>Создание прогноза</returns>
    Task<Forecast> GenerateAsync(int clientId);
}
