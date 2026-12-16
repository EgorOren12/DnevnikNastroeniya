using DnevnikNastroeniya.Data;
using DnevnikNastroeniya.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DnevnikNastroeniya.Services
{
    /// <summary>
    /// Добавляет, изменяет, удаляет и загружает дневниковые записи пользователя
    /// </summary>
    public class RecordService : IRecordService
    {
        /// <summary>
        /// Выполняет операцию: get records
        /// </summary>
        public List<Record> GetRecords(int clientId)
        {
            using var context = new AppDbContext();

            return context.Records
                .AsNoTracking()
                .Where(record => record.IdClient == clientId)
                .Include(record => record.Scale)
                .Include(record => record.Tags)
                .Include(record => record.Factor_Types)
                .OrderByDescending(record => record.CreationDate)
                .ThenByDescending(record => record.TimeOfCreation)
                .ToList();
        }

        /// <summary>
        /// Выполняет операцию: get record
        /// </summary>
        public Record? GetRecord(int recordId, int clientId)
        {
            using var context = new AppDbContext();

            return context.Records
                .Include(record => record.Scale)
                .Include(record => record.Tags)
                .Include(record => record.Factor_Types)
                .FirstOrDefault(record =>
                    record.Id == recordId &&
                    record.IdClient == clientId);
        }

        /// <summary>
        /// Выполняет операцию: get mood scales
        /// </summary>
        public List<Mood_Scale> GetMoodScales()
        {
            using var context = new AppDbContext();

            return context.Mood_Scales
                .AsNoTracking()
                .OrderBy(scale => scale.Id)
                .ToList();
        }

        /// <summary>
        /// Выполняет операцию: get tags
        /// </summary>
        public List<Tag> GetTags()
        {
            using var context = new AppDbContext();

            return context.Tags
                .AsNoTracking()
                .OrderBy(tag => tag.Name)
                .ToList();
        }

        /// <summary>
        /// Выполняет операцию: get factors
        /// </summary>
        public List<Factor_Type> GetFactors()
        {
            using var context = new AppDbContext();

            return context.Factor_Types
                .AsNoTracking()
                .OrderBy(factor => factor.Name)
                .ToList();
        }

        /// <summary>
        /// Выполняет операцию: add record
        /// </summary>
        public void AddRecord(Record record)
        {
            ArgumentNullException.ThrowIfNull(record);

            ValidateRecord(record);
            using var context = new AppDbContext();

            bool clientExists = context.Clients.Any(client => client.Id == record.IdClient);
            if (!clientExists) throw new InvalidOperationException("Пользователь не найден. Повторно войдите в приложение.");
            var scale = context.Mood_Scales.FirstOrDefault(item => item.Id == record.IdScale);
            if (scale == null) throw new InvalidOperationException("Выбранная шкала настроения больше не существует.");
            if (record.Mood_Level < scale.Min_Value || record.Mood_Level > scale.Max_Value)
                throw new ArgumentOutOfRangeException(nameof(record), $"Уровень настроения должен быть от {scale.Min_Value} до {scale.Max_Value}.");

            record.Id = 0;

            if (record.Tags.Count > 0)
            {
                var tagIds = record.Tags.Select(tag => tag.Id).ToList();

                record.Tags = context.Tags
                    .Where(tag => tagIds.Contains(tag.Id))
                    .ToList();
            }

            if (record.Factor_Types.Count > 0)
            {
                var factorIds = record.Factor_Types
                    .Select(factor => factor.Id)
                    .ToList();

                record.Factor_Types = context.Factor_Types
                    .Where(factor => factorIds.Contains(factor.Id))
                    .ToList();
            }

            context.Records.Add(record);
            context.SaveChanges();
        }

        /// <summary>
        /// Выполняет операцию: update record
        /// </summary>
        public void UpdateRecord(Record updatedRecord, int clientId)
        {
            ArgumentNullException.ThrowIfNull(updatedRecord);

            ValidateRecord(updatedRecord);
            using var context = new AppDbContext();

            var scale = context.Mood_Scales.FirstOrDefault(item => item.Id == updatedRecord.IdScale);
            if (scale == null) throw new InvalidOperationException("Выбранная шкала настроения больше не существует.");
            if (updatedRecord.Mood_Level < scale.Min_Value || updatedRecord.Mood_Level > scale.Max_Value)
                throw new ArgumentOutOfRangeException(nameof(updatedRecord), $"Уровень настроения должен быть от {scale.Min_Value} до {scale.Max_Value}.");

            var existingRecord = context.Records
                .Include(record => record.Tags)
                .Include(record => record.Factor_Types)
                .FirstOrDefault(record =>
                    record.Id == updatedRecord.Id &&
                    record.IdClient == clientId);

            if (existingRecord == null)
            {
                throw new InvalidOperationException(
                    "Запись не найдена");
            }

            existingRecord.CreationDate = updatedRecord.CreationDate;
            existingRecord.TimeOfCreation = updatedRecord.TimeOfCreation;
            existingRecord.Mood_Level = updatedRecord.Mood_Level;
            existingRecord.Comment = updatedRecord.Comment;
            existingRecord.DateOfCreationNote = updatedRecord.DateOfCreationNote;
            existingRecord.IdScale = updatedRecord.IdScale;

            var tagIds = updatedRecord.Tags
                .Select(tag => tag.Id)
                .Distinct()
                .ToList();

            var factorIds = updatedRecord.Factor_Types
                .Select(factor => factor.Id)
                .Distinct()
                .ToList();

            existingRecord.Tags.Clear();
            existingRecord.Factor_Types.Clear();

            var selectedTags = context.Tags
                .Where(tag => tagIds.Contains(tag.Id))
                .ToList();

            var selectedFactors = context.Factor_Types
                .Where(factor => factorIds.Contains(factor.Id))
                .ToList();

            foreach (var tag in selectedTags)
                existingRecord.Tags.Add(tag);

            foreach (var factor in selectedFactors)
                existingRecord.Factor_Types.Add(factor);

            context.SaveChanges();
        }

        /// <summary>
        /// Выполняет операцию: delete record
        /// </summary>
        public void DeleteRecord(int recordId, int clientId)
        {
            using var context = new AppDbContext();

            var record = context.Records
                .FirstOrDefault(item =>
                    item.Id == recordId &&
                    item.IdClient == clientId);

            if (record == null)
            {
                throw new InvalidOperationException(
                    "Запись не найдена");
            }

            context.Records.Remove(record);
            context.SaveChanges();
        }

        /// <summary>
        /// Проверяет заполнение и корректность данных дневниковой записи
        /// </summary>
        private static void ValidateRecord(Record record)
        {
            if (record.IdClient <= 0)
                throw new ArgumentException("Не определён пользователь записи.");
            if (record.IdScale <= 0)
                throw new ArgumentException("Не выбрана шкала настроения.");
            if (record.CreationDate == default || record.CreationDate.Date > DateTime.Today)
                throw new ArgumentException("Дата записи указана некорректно: нельзя указать будущую дату.");
            if ((record.Comment ?? string.Empty).Length > 2000)
                throw new ArgumentException("Комментарий не должен превышать 2000 символов.");
            if (record.Tags == null || record.Factor_Types == null)
                throw new ArgumentException("Список тегов или факторов имеет некорректное значение.");
        }

    }

}
