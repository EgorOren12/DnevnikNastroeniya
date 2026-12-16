using System;
using System.Collections.Generic;
using System.Text;

namespace DnevnikNastroeniya.Models
{
    /// <summary>
    /// Хранит тег, которым пользователь помечает дневниковые записи
    /// </summary>
    public class Tag
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Record> Notes { get; set; } = new();
    }
}
