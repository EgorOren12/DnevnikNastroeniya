using System;
using System.Collections.Generic;
using System.Text;

namespace DnevnikNastroeniya.Models.Statistics
{
    /// <summary>
    /// Хранит статистику влияния факторов на настроение
    /// </summary>
    public class FactorStatistic
    {
        public string FactorName { get; set; } = string.Empty;
        public int RecordsCount { get; set; }
        public double AverageMood { get; set; }
    }
}
