using DnevnikNastroeniya.Data;
using DnevnikNastroeniya.Models.Statistics;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DnevnikNastroeniya.Services
{
    public class StatisticsService
    {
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
                .GroupBy(record => record.Scale?.Name ?? "Шкала не указана")
                .Select(group => new MoodDistributionStatistic
                {
                    MoodName = group.Key,
                    RecordsCount = group.Count()
                })
                .OrderByDescending(item => item.RecordsCount)
                .ToList();
        }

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
                .SelectMany(record => record.Factor_Types)
                .GroupBy(factor => factor.Name)
                .Select(group => new FactorStatistic
                {
                    FactorName = group.Key,
                    RecordsCount = group.Count()
                })
                .OrderByDescending(item => item.RecordsCount)
                .ToList();
        }
    }
}
