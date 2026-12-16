using System;
using System.Collections.Generic;
using System.Text;

namespace DnevnikNastroeniya.Commands
{
    /// <summary>
    /// Описывает i command в приложении
    /// </summary>
    public interface ICommand
    {
        /// <summary>
        /// Выполняет операцию execute
        /// </summary>
        void Execute();
    }
}
