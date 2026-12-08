using DnevnikNastroeniya.Data;
using DnevnikNastroeniya.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DnevnikNastroeniya.Services
{
    public class RecordService
    {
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

        public List<Mood_Scale> GetMoodScales()
        {
            using var context = new AppDbContext();

            return context.Mood_Scales
                .AsNoTracking()
                .OrderBy(scale => scale.Id)
                .ToList();
        }

        public List<Tag> GetTags()
        {
            using var context = new AppDbContext();

            return context.Tags
                .AsNoTracking()
                .OrderBy(tag => tag.Name)
                .ToList();
        }

        public List<Factor_Type> GetFactors()
        {
            using var context = new AppDbContext();

            return context.Factor_Types
                .AsNoTracking()
                .OrderBy(factor => factor.Name)
                .ToList();
        }

        public void AddRecord(Record record)
        {
            ArgumentNullException.ThrowIfNull(record);

            using var context = new AppDbContext();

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

        public void UpdateRecord(Record updatedRecord, int clientId)
        {
            ArgumentNullException.ThrowIfNull(updatedRecord);

            using var context = new AppDbContext();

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
    }
}
