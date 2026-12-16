using System.Threading.Tasks;
using DnevnikNastroeniya.Models;

namespace DnevnikNastroeniya.Services
{
    /// <summary>
    /// Описывает i forecast strategy в приложении
    /// </summary>
    public interface IForecastStrategy
    {
        /// <summary>
        /// Отправляет записи пользователя в DeepSeek, получает прогноз и сохраняет его в базе данных
        /// </summary>
        Task<Forecast> GenerateForecastAsync(int clientId);
    }
}