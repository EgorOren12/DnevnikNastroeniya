using BookCrossing.Models;
using DnevnikNastroeniya.Data;
using DnevnikNastroeniya.Models.Statistics;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DnevnikNastroeniya.Services
{
    /// <summary>
    /// Рассчитывает статистику настроения и использования тегов за выбранный период
    /// </summary>
    public class StatisticsService : IStatisticsService
    {
        /// <summary>
        /// Выполняет операцию: get daily mood statistics
        /// </summary>
        public List<DailyMoodStatistic> GetDailyMoodStatistics(
            int clientId,
            DateTime? from = null,
            DateTime? to = null)
        {
            using var context = new AppDbContext();

            var query = context.Records
                .AsNoTracking()
                .Where(record => record.IdClient == clientId);

            if (from.HasValue)
            {
                query = query.Where(record =>
                    record.CreationDate >= from.Value.Date);
            }

            if (to.HasValue)
            {
                DateTime exclusiveEnd = to.Value.Date.AddDays(1);

                query = query.Where(record =>
                    record.CreationDate < exclusiveEnd);
            }

            return query
                .ToList()
                .GroupBy(record => record.CreationDate.Date)
                .Select(group => new DailyMoodStatistic
                {
                    Date = group.Key,
                    AverageMood = group.Average(record => record.Mood_Level),
                    RecordsCount = group.Count()
                })
                .OrderBy(item => item.Date)
                .ToList();
        }

        /// <summary>
        /// Выполняет операцию: get mood distribution
        /// </summary>
        public List<MoodDistributionStatistic> GetMoodDistribution(
            int clientId,
            DateTime? from = null,
            DateTime? to = null)
        {
            using var context = new AppDbContext();

            var query = context.Records
                .AsNoTracking()
                .Where(record => record.IdClient == clientId);

            if (from.HasValue)
            {
                query = query.Where(record =>
                    record.CreationDate >= from.Value.Date);
            }

            if (to.HasValue)
            {
                DateTime exclusiveEnd = to.Value.Date.AddDays(1);

                query = query.Where(record =>
                    record.CreationDate < exclusiveEnd);
            }

            var records = query
                .Include(record => record.Scale)
                .ToList();

            return records
                .GroupBy(record => new
                {
                    ScaleName = record.Scale?.Name ?? "Шкала не указана",
                    record.Mood_Level
                })
                .Select(group => new MoodDistributionStatistic
                {
                    MoodName = $"{group.Key.ScaleName}: {group.Key.Mood_Level}",
                    RecordsCount = group.Count()
                })
                .OrderByDescending(item => item.RecordsCount)
                .ThenBy(item => item.MoodName)
                .ToList();
        }

        /// <summary>
        /// Выполняет операцию: get factor statistics
        /// </summary>
        public List<FactorStatistic> GetFactorStatistics(
            int clientId,
            DateTime? from = null,
            DateTime? to = null)
        {
            using var context = new AppDbContext();

            var query = context.Records
                .AsNoTracking()
                .Where(record => record.IdClient == clientId);

            if (from.HasValue)
            {
                query = query.Where(record =>
                    record.CreationDate >= from.Value.Date);
            }

            if (to.HasValue)
            {
                DateTime exclusiveEnd = to.Value.Date.AddDays(1);

                query = query.Where(record =>
                    record.CreationDate < exclusiveEnd);
            }

            var records = query
                .Include(record => record.Factor_Types)
                .ToList();

            return records
                .SelectMany(record => record.Factor_Types.Select(factor => new
                {
                    Factor = factor,
                    MoodLevel = record.Mood_Level
                }))
                .GroupBy(item => item.Factor.Name)
                .Select(group => new FactorStatistic
                {
                    FactorName = group.Key,
                    RecordsCount = group.Count(),
                    AverageMood = group.Average(item => item.MoodLevel)
                })
                .OrderByDescending(item => item.RecordsCount)
                .ToList();
        }

        /// <summary>
        /// Выполняет операцию: get tag statistics
        /// </summary>
        public List<TagStatistic> GetTagStatistics(
            int clientId,
            DateTime? from = null,
            DateTime? to = null)
        {
            using var context = new AppDbContext();

            var query = context.Records
                .AsNoTracking()
                .Where(record => record.IdClient == clientId);

            if (from.HasValue)
                query = query.Where(record => record.CreationDate >= from.Value.Date);

            if (to.HasValue)
            {
                DateTime exclusiveEnd = to.Value.Date.AddDays(1);
                query = query.Where(record => record.CreationDate < exclusiveEnd);
            }

            var records = query
                .Include(record => record.Tags)
                .ToList();

            return records
                .SelectMany(record => record.Tags)
                .GroupBy(tag => tag.Name)
                .Select(group => new TagStatistic
                {
                    TagName = group.Key,
                    RecordsCount = group.Count()
                })
                .OrderByDescending(item => item.RecordsCount)
                .ThenBy(item => item.TagName)
                .ToList();
        }

        /// <summary>
        /// Выполняет операцию: get period forecast
        /// </summary>
        public List<PeriodMoodForecast> GetPeriodForecast(int clientId, int days)
        {
            if (days < 1 || days > 90)
                throw new ArgumentOutOfRangeException(nameof(days), "Период прогноза должен быть от 1 до 90 дней.");

            var history = GetDailyMoodStatistics(clientId)
                .OrderBy(item => item.Date)
                .ToList();

            if (history.Count < 3)
                throw new InvalidOperationException("Для прогноза нужно минимум три дня с записями о настроении.");

            DateTime firstDate = history.Min(item => item.Date);
            DateTime lastDate = history.Max(item => item.Date);
            double[] xValues = history.Select(item => (item.Date - firstDate).TotalDays).ToArray();
            double meanX = xValues.Average();
            double meanY = history.Average(item => item.AverageMood);
            double numerator = 0;
            double denominator = 0;
            for (int i = 0; i < history.Count; i++)
            {
                numerator += (xValues[i] - meanX) * (history[i].AverageMood - meanY);
                denominator += (xValues[i] - meanX) * (xValues[i] - meanX);
            }

            double slope = denominator == 0 ? 0 : numerator / denominator;
            var result = new List<PeriodMoodForecast>();

            for (int day = 1; day <= days; day++)
            {
                double futureX = (lastDate.AddDays(day) - firstDate).TotalDays;
                double predicted = Math.Clamp(meanY + slope * (futureX - meanX), 1.0, 10.0);
                result.Add(new PeriodMoodForecast
                {
                    Date = lastDate.AddDays(day),
                    PredictedMood = Math.Round(predicted, 2)
                });
            }

            return result;
        }

        /// <summary>
        /// Выполняет операцию: get decline risk
        /// </summary>
        public DeclineRiskStatistic GetDeclineRisk(int clientId)
        {
            var recent = GetDailyMoodStatistics(clientId)
                .OrderBy(item => item.Date)
                .TakeLast(14)
                .ToList();

            if (recent.Count < 3)
                throw new InvalidOperationException("Для оценки риска нужно минимум три дня с записями о настроении.");

            double lowMoodShare = recent.Count(item => item.AverageMood <= 4.0) / (double)recent.Count;
            double firstHalf = recent.Take(Math.Max(1, recent.Count / 2)).Average(item => item.AverageMood);
            double secondHalf = recent.Skip(recent.Count / 2).Average(item => item.AverageMood);
            double decline = Math.Clamp((firstHalf - secondHalf) / 3.0, 0.0, 1.0);
            double probability = Math.Clamp(0.65 * lowMoodShare + 0.35 * decline, 0.0, 1.0);

            return new DeclineRiskStatistic
            {
                ProbabilityPercent = (int)Math.Round(probability * 100),
                Description = probability >= 0.65 ? "Повышенная оценка риска" : probability >= 0.35 ? "Умеренная оценка риска" : "Низкая оценка риска",
                SampleDays = recent.Count
            };
        }

        /// <summary>
        /// Выполняет операцию: get recommendations
        /// </summary>
        public List<string> GetRecommendations(int clientId, DateTime? from = null, DateTime? to = null)
        {
            var daily = GetDailyMoodStatistics(clientId, from, to);
            if (daily.Count == 0)
                return new List<string> { "Пока недостаточно записей. Продолжайте вести дневник, чтобы получить персональные наблюдения." };

            double overall = daily.Sum(x => x.AverageMood * x.RecordsCount) / daily.Sum(x => x.RecordsCount);
            var factors = GetFactorStatistics(clientId, from, to);
            var tags = GetTagStatistics(clientId, from, to);
            var recommendations = new List<string>();

            foreach (var factor in factors.Where(x => x.RecordsCount >= 2).OrderBy(x => x.AverageMood).Take(3))
            {
                if (factor.AverageMood <= overall - 1.0)
                    recommendations.Add($"В записях с фактором «{factor.FactorName}» среднее настроение ниже общего ({factor.AverageMood:0.0} против {overall:0.0}). Попробуйте понаблюдать за этим обстоятельством и отмечать, в каких ситуациях оно возникает.");
                /// <summary>
                /// Выполняет операцию: if
                /// </summary>
                else if (factor.AverageMood >= overall + 1.0)
                    recommendations.Add($"Записи с фактором «{factor.FactorName}» связаны с более высокими оценками настроения ({factor.AverageMood:0.0}). Отмечайте, что именно в таких ситуациях помогает вам.");
            }

            if (tags.Count > 0)
                recommendations.Add($"Чаще всего вы используете тег «{tags[0].TagName}» ({tags[0].RecordsCount} записей). Можно добавлять к нему короткий комментарий, чтобы точнее отслеживать контекст.");

            if (recommendations.Count == 0)
                recommendations.Add("Пока не выявлено устойчивых различий между настроением и отмеченными факторами. Продолжайте регулярно фиксировать настроение, факторы и теги.");

            recommendations.Add("Эти наблюдения показывают статистические совпадения в дневнике и не доказывают, что конкретный фактор является причиной изменения настроения.");
            return recommendations;
        }

        /// <summary>
        /// Выполняет операцию: build text report
        /// </summary>
        public string BuildTextReport(int clientId, DateTime? from = null, DateTime? to = null)
        {
            var daily = GetDailyMoodStatistics(clientId, from, to);
            var factors = GetFactorStatistics(clientId, from, to);
            var tags = GetTagStatistics(clientId, from, to);
            var recommendations = GetRecommendations(clientId, from, to);
            int count = daily.Sum(x => x.RecordsCount);
            double? average = count == 0 ? null : daily.Sum(x => x.AverageMood * x.RecordsCount) / count;

            var lines = new List<string>
            {
                "ОТЧЁТ ПО ДНЕВНИКУ НАСТРОЕНИЯ",
                $"Период: {(from.HasValue ? from.Value.ToString("dd.MM.yyyy") : "начало ведения дневника")} — {(to.HasValue ? to.Value.ToString("dd.MM.yyyy") : "текущая дата")}",
                $"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}",
                "",
                $"Количество записей: {count}",
                $"Среднее настроение: {(average.HasValue ? average.Value.ToString("0.00") : "нет данных")}",
                "",
                "ДИНАМИКА ПО ДНЯМ:"
            };
            lines.AddRange(daily.Select(x => $"{x.Date:dd.MM.yyyy}: {x.AverageMood:0.00} (записей: {x.RecordsCount})"));
            lines.AddRange(new[] { "", "ЧАСТО ИСПОЛЬЗУЕМЫЕ ТЕГИ:" });
            lines.AddRange(tags.Take(10).Select(x => $"{x.TagName}: {x.RecordsCount}"));
            lines.AddRange(new[] { "", "ФАКТОРЫ:" });
            lines.AddRange(factors.Take(10).Select(x => $"{x.FactorName}: {x.RecordsCount} записей, среднее настроение {x.AverageMood:0.00}"));
            lines.AddRange(new[] { "", "ОЦЕНКА РИСКА ЭМОЦИОНАЛЬНОГО СПАДА:" });
            try
            {
                var risk = GetDeclineRisk(clientId);
                lines.Add($"{risk.ProbabilityPercent}% — {risk.Description} (по {risk.SampleDays} последним дням с записями). Оценка эвристическая.");
            }
            catch (InvalidOperationException)
            {
                lines.Add("Недостаточно данных для оценки.");
            }
            lines.AddRange(new[] { "", "РЕКОМЕНДАЦИИ И НАБЛЮДЕНИЯ:" });
            lines.AddRange(recommendations.Select((x, i) => $"{i + 1}. {x}"));
            return string.Join(Environment.NewLine, lines);
        }

    }
}
