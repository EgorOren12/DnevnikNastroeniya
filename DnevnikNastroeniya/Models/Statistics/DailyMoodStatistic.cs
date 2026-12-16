using System;
using System.Collections.Generic;
using System.Text;

namespace DnevnikNastroeniya.Models.Statistics
{
    /// <summary>
    /// Хранит статистику изменения настроения по дням
    /// </summary>
    public class DailyMoodStatistic
    {
        public DateTime Date { get; set; }

        public double AverageMood { get; set; }

        public int RecordsCount { get; set; }
    }
}
