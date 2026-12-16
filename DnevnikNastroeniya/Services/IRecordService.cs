using DnevnikNastroeniya.Models;

namespace DnevnikNastroeniya.Services;

/// <summary>Операции чтения и изменения дневниковых записей и связанных справочников.</summary>
public interface IRecordService
{
    List<Record> GetRecords(int clientId);
    Record? GetRecord(int recordId, int clientId);
    List<Mood_Scale> GetMoodScales();
    List<Tag> GetTags();
    List<Factor_Type> GetFactors();
    void AddRecord(Record record);
    void UpdateRecord(Record updatedRecord, int clientId);
    void DeleteRecord(int recordId, int clientId);
}
