using System;
using System.Collections.Generic;
using System.Text;

namespace DnevnikNastroeniya.Models.Statistics
{
    /// <summary>
    /// Хранит рассчитанную вероятность эмоционального спада
    /// </summary>
    public class DeclineRiskStatistic
    {
        public int ProbabilityPercent { get; set; }
        public string Description { get; set; } = string.Empty;
        public int SampleDays { get; set; }
    }
}
