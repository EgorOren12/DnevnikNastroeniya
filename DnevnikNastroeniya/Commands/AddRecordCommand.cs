using DnevnikNastroeniya.Data;
using DnevnikNastroeniya.Models;

namespace DnevnikNastroeniya.Commands
{
    /// <summary>
    /// Описывает add record command в приложении
    /// </summary>
    public class AddRecordCommand : ICommand
    {
        private readonly Record _record;
        /// <summary>
        /// Сохраняет новую дневниковую запись
        /// </summary>
        public AddRecordCommand(Record record)
        {
            _record = record;
        }
        /// <summary>
        /// Выполняет операцию: execute
        /// </summary>
        public void Execute()
        {
            using (var context = new AppDbContext())
            {
                context.Records.Add(_record);
                context.SaveChanges();
            }
        }
    }
}