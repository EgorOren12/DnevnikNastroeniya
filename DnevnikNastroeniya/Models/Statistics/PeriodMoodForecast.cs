using System;
using System.Collections.Generic;
using System.Text;

namespace DnevnikNastroeniya.Models.Statistics
{
    public class PeriodMoodForecast
    {
        public DateTime Date { get; set; }
        public double PredictedMood { get; set; }
    }
}
