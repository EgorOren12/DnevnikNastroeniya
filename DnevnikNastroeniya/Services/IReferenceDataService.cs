using System.Collections.Generic;
using DnevnikNastroeniya.Models;

namespace DnevnikNastroeniya.Services
{
    public interface IReferenceDataService
    {
        List<Tag> GetTags();
        void AddTag(string name);
        void UpdateTag(int id, string name);
        void DeleteTag(int id);

        List<Mood_Scale> GetMoodScales();
        void AddMoodScale(string name, int minValue, int maxValue);
        void UpdateMoodScale(int id, string name, int minValue, int maxValue);
        void DeleteMoodScale(int id);

        List<Factor_Type> GetFactors();
        void AddFactor(string name);
        void UpdateFactor(int id, string name);
        void DeleteFactor(int id);
    }
}