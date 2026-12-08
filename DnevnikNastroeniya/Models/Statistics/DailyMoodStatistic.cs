using System;
using System.Collections.Generic;
using System.Text;

namespace DnevnikNastroeniya.Models.Statistics
{
    public class DailyMoodStatistic
    {
        public DateTime Date { get; set; }

        public double AverageMood { get; set; }

        public int RecordsCount { get; set; }
    }
}
