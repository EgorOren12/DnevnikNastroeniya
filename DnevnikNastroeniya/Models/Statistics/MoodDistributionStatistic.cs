using System;
using System.Collections.Generic;
using System.Text;

namespace DnevnikNastroeniya.Models.Statistics
{
    /// <summary>
    /// Хранит распределение оценок настроения за выбранный период
    /// </summary>
    public class MoodDistributionStatistic
    {
        public string MoodName { get; set; } = string.Empty;

        public int RecordsCount { get; set; }
    }
}
