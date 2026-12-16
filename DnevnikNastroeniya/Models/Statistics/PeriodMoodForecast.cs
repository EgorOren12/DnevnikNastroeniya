using System;
using System.Collections.Generic;
using System.Text;

namespace DnevnikNastroeniya.Models.Statistics
{
    /// <summary>
    /// Хранит прогноз настроения на заданный период
    /// </summary>
    public class PeriodMoodForecast
    {
        public DateTime Date { get; set; }
        public double PredictedMood { get; set; }
    }
}
