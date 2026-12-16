using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCrossing.Models
{
    /// <summary>
    /// Хранит статистику использования тегов за выбранный период
    /// </summary>
    public class TagStatistic
    {
        public string TagName { get; set; } = string.Empty;
        public int RecordsCount { get; set; }
    }
}
