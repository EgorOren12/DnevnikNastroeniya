using DnevnikNastroeniya.Data;
using DnevnikNastroeniya.Models;
using Microsoft.EntityFrameworkCore;

namespace DnevnikNastroeniya.Services;

public sealed class ForecastService : IForecastService
{
    private readonly IForecastStrategy _forecastStrategy;
    /// <summary>
    /// Создаёт сервис с внедрённой стратегией прогнозирования
    /// </summary>
    public ForecastService(IForecastStrategy forecastStrategy) => _forecastStrategy = forecastStrategy;

    /// <summary>
    /// Возвращает последний сохранённый прогноз пользователя
    /// </summary>
    public Forecast? GetLatest(int clientId)
    {
        using var context = new AppDbContext();
        return context.Forecasts.Include(x => x.Note)
            .Where(x => x.Note != null && x.Note.IdClient == clientId)
            .OrderByDescending(x => x.CreationDate).FirstOrDefault();
    }

    /// <summary>
    /// Запускает генерацию прогноза через выбранную стратегию
    /// </summary>
    public Task<Forecast> GenerateAsync(int clientId) => _forecastStrategy.GenerateForecastAsync(clientId);
}

