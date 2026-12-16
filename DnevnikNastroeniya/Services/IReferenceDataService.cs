using System.Collections.Generic;
using DnevnikNastroeniya.Models;

namespace DnevnikNastroeniya.Services
{
    /// <summary>
    /// Описывает i reference data service в приложении
    /// </summary>
    public interface IReferenceDataService
    {
        /// <summary>
        /// Выполняет операцию: get tags
        /// </summary>
        List<Tag> GetTags();
        /// <summary>
        /// Добавляет новый тег в справочник
        /// </summary>
        void AddTag(string name);
        /// <summary>
        /// Изменяет название или данные существующего тега
        /// </summary>
        void UpdateTag(int id, string name);
        /// <summary>
        /// Удаляет тег из справочника
        /// </summary>
        void DeleteTag(int id);

        /// <summary>
        /// Выполняет операцию: get mood scales
        /// </summary>
        List<Mood_Scale> GetMoodScales();
        /// <summary>
        /// Выполняет операцию: add mood scale
        /// </summary>
        void AddMoodScale(string name, int minValue, int maxValue);
        /// <summary>
        /// Выполняет операцию: update mood scale
        /// </summary>
        void UpdateMoodScale(int id, string name, int minValue, int maxValue);
        /// <summary>
        /// Выполняет операцию: delete mood scale
        /// </summary>
        void DeleteMoodScale(int id);

        /// <summary>
        /// Выполняет операцию: get factors
        /// </summary>
        List<Factor_Type> GetFactors();
        /// <summary>
        /// Добавляет новый фактор настроения в справочник
        /// </summary>
        void AddFactor(string name);
        /// <summary>
        /// Изменяет данные фактора настроения
        /// </summary>
        void UpdateFactor(int id, string name);
        /// <summary>
        /// Удаляет фактор настроения из справочника
        /// </summary>
        void DeleteFactor(int id);
    }
}
