using DnevnikNastroeniya.Models;

namespace DnevnikNastroeniya.Services;

/// <summary>Контракт доступа к прогнозам настроения.</summary>
public interface IForecastService
{
    Forecast? GetLatest(int clientId);
    Task<Forecast> GenerateAsync(int clientId);
}
