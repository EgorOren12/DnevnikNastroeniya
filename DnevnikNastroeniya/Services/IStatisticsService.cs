using DnevnikNastroeniya.Models.Statistics;
using BookCrossing.Models;

namespace DnevnikNastroeniya.Services;

public interface IStatisticsService
{
    List<DailyMoodStatistic> GetDailyMoodStatistics(int clientId, DateTime? from = null, DateTime? to = null);
    List<MoodDistributionStatistic> GetMoodDistribution(int clientId, DateTime? from = null, DateTime? to = null);
    List<FactorStatistic> GetFactorStatistics(int clientId, DateTime? from = null, DateTime? to = null);
    List<TagStatistic> GetTagStatistics(int clientId, DateTime? from = null, DateTime? to = null);
    List<PeriodMoodForecast> GetPeriodForecast(int clientId, int days);
    DeclineRiskStatistic GetDeclineRisk(int clientId);
    List<string> GetRecommendations(int clientId, DateTime? from = null, DateTime? to = null);
    string BuildTextReport(int clientId, DateTime? from = null, DateTime? to = null);
}
