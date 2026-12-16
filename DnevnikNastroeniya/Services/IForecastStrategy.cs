using System.Threading.Tasks;
using DnevnikNastroeniya.Models;

namespace DnevnikNastroeniya.Services
{
    public interface IForecastStrategy
    {
        Task<Forecast> GenerateForecastAsync(int clientId);
    }
}