using DnevnikNastroeniya.Models;

namespace DnevnikNastroeniya.Services;

/// <summary>
/// Описывает i record service в приложении
/// </summary>
public interface IRecordService
{
    /// <summary>
    /// Выполняет операцию: get records
    /// </summary>
    List<Record> GetRecords(int clientId);
    /// <summary>
    /// Выполняет операцию: get record
    /// </summary>
    Record? GetRecord(int recordId, int clientId);
    /// <summary>
    /// Выполняет операцию: get mood scales
    /// </summary>
    List<Mood_Scale> GetMoodScales();
    /// <summary>
    /// Выполняет операцию: get tags
    /// </summary>
    List<Tag> GetTags();
    /// <summary>
    /// Выполняет операцию: get factors
    /// </summary>
    List<Factor_Type> GetFactors();
    /// <summary>
    /// Выполняет операцию: add record
    /// </summary>
    void AddRecord(Record record);
    /// <summary>
    /// Выполняет операцию: update record
    /// </summary>
    void UpdateRecord(Record updatedRecord, int clientId);
    /// <summary>
    /// Выполняет операцию: delete record
    /// </summary>
    void DeleteRecord(int recordId, int clientId);
}
