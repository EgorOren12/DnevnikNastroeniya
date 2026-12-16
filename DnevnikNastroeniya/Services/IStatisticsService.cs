using DnevnikNastroeniya.Models.Statistics;
using BookCrossing.Models;

namespace DnevnikNastroeniya.Services;

/// <summary>
/// Описывает i statistics service в приложении
/// </summary>
public interface IStatisticsService
{
    /// <summary>
    /// Выполняет операцию: get daily mood statistics
    /// </summary>
    List<DailyMoodStatistic> GetDailyMoodStatistics(int clientId, DateTime? from = null, DateTime? to = null);
    /// <summary>
    /// Выполняет операцию: get mood distribution
    /// </summary>
    List<MoodDistributionStatistic> GetMoodDistribution(int clientId, DateTime? from = null, DateTime? to = null);
    /// <summary>
    /// Выполняет операцию: get factor statistics
    /// </summary>
    List<FactorStatistic> GetFactorStatistics(int clientId, DateTime? from = null, DateTime? to = null);
    /// <summary>
    /// Выполняет операцию: get tag statistics
    /// </summary>
    List<TagStatistic> GetTagStatistics(int clientId, DateTime? from = null, DateTime? to = null);
    /// <summary>
    /// Выполняет операцию: get period forecast
    /// </summary>
    List<PeriodMoodForecast> GetPeriodForecast(int clientId, int days);
    /// <summary>
    /// Выполняет операцию: get decline risk
    /// </summary>
    DeclineRiskStatistic GetDeclineRisk(int clientId);
    /// <summary>
    /// Выполняет операцию: get recommendations
    /// </summary>
    List<string> GetRecommendations(int clientId, DateTime? from = null, DateTime? to = null);
    /// <summary>
    /// Выполняет операцию: build text report
    /// </summary>
    string BuildTextReport(int clientId, DateTime? from = null, DateTime? to = null);
}
