using System;
using System.Collections.Generic;
using System.Linq;
using DnevnikNastroeniya.Data;
using DnevnikNastroeniya.Models;
using Microsoft.EntityFrameworkCore;

namespace DnevnikNastroeniya.Services
{
    public class ReferenceDataService : IReferenceDataService
    {
        public List<Tag> GetTags()
        {
            using var context = new AppDbContext();

            return context.Tags
                .AsNoTracking()
                .OrderBy(tag => tag.Name)
                .ToList();
        }

        public void AddTag(string name)
        {
            ValidateName(name);

            using var context = new AppDbContext();

            if (context.Tags.Any(tag => tag.Name == name.Trim()))
                throw new InvalidOperationException("Тег с таким названием уже существует.");

            context.Tags.Add(new Tag
            {
                Name = name.Trim()
            });

            context.SaveChanges();
        }

        public void UpdateTag(int id, string name)
        {
            ValidateName(name);

            using var context = new AppDbContext();

            var tag = context.Tags.FirstOrDefault(item => item.Id == id);

            if (tag == null)
                throw new InvalidOperationException("Тег не найден.");

            if (context.Tags.Any(item =>
                    item.Id != id && item.Name == name.Trim()))
            {
                throw new InvalidOperationException(
                    "Тег с таким названием уже существует.");
            }

            tag.Name = name.Trim();
            context.SaveChanges();
        }

        public void DeleteTag(int id)
        {
            using var context = new AppDbContext();

            var tag = context.Tags
                .Include(item => item.Notes)
                .FirstOrDefault(item => item.Id == id);

            if (tag == null)
                throw new InvalidOperationException("Тег не найден.");

            tag.Notes.Clear();

            context.Tags.Remove(tag);
            context.SaveChanges();
        }

        public List<Mood_Scale> GetMoodScales()
        {
            using var context = new AppDbContext();

            return context.Mood_Scales
                .AsNoTracking()
                .OrderBy(scale => scale.Id)
                .ToList();
        }

        public void AddMoodScale(string name, int minValue, int maxValue)
        {
            ValidateName(name);
            ValidateScaleRange(minValue, maxValue);

            using var context = new AppDbContext();

            if (context.Mood_Scales.Any(scale => scale.Name == name.Trim()))
                throw new InvalidOperationException(
                    "Шкала с таким названием уже существует.");

            context.Mood_Scales.Add(new Mood_Scale
            {
                Name = name.Trim(),
                Min_Value = minValue,
                Max_Value = maxValue
            });

            context.SaveChanges();
        }

        public void UpdateMoodScale(
            int id,
            string name,
            int minValue,
            int maxValue)
        {
            ValidateName(name);
            ValidateScaleRange(minValue, maxValue);

            using var context = new AppDbContext();

            var scale = context.Mood_Scales
                .FirstOrDefault(item => item.Id == id);

            if (scale == null)
                throw new InvalidOperationException("Шкала не найдена.");

            if (context.Mood_Scales.Any(item =>
                    item.Id != id && item.Name == name.Trim()))
            {
                throw new InvalidOperationException(
                    "Шкала с таким названием уже существует.");
            }

            scale.Name = name.Trim();
            scale.Min_Value = minValue;
            scale.Max_Value = maxValue;

            context.SaveChanges();
        }

        public void DeleteMoodScale(int id)
        {
            using var context = new AppDbContext();

            var scale = context.Mood_Scales
                .FirstOrDefault(item => item.Id == id);

            if (scale == null)
                throw new InvalidOperationException("Шкала не найдена.");

            bool isUsed = context.Records.Any(record => record.IdScale == id);

            if (isUsed)
            {
                throw new InvalidOperationException(
                    "Нельзя удалить шкалу, которая используется в записях. " +
                    "Сначала измените шкалу в связанных записях.");
            }

            context.Mood_Scales.Remove(scale);
            context.SaveChanges();
        }

        public List<Factor_Type> GetFactors()
        {
            using var context = new AppDbContext();

            return context.Factor_Types
                .AsNoTracking()
                .OrderBy(factor => factor.Name)
                .ToList();
        }

        public void AddFactor(string name)
        {
            ValidateName(name);

            using var context = new AppDbContext();

            if (context.Factor_Types.Any(factor => factor.Name == name.Trim()))
                throw new InvalidOperationException(
                    "Фактор с таким названием уже существует.");

            context.Factor_Types.Add(new Factor_Type
            {
                Name = name.Trim()
            });

            context.SaveChanges();
        }

        public void UpdateFactor(int id, string name)
        {
            ValidateName(name);

            using var context = new AppDbContext();

            var factor = context.Factor_Types
                .FirstOrDefault(item => item.Id == id);

            if (factor == null)
                throw new InvalidOperationException("Фактор не найден.");

            if (context.Factor_Types.Any(item =>
                    item.Id != id && item.Name == name.Trim()))
            {
                throw new InvalidOperationException(
                    "Фактор с таким названием уже существует.");
            }

            factor.Name = name.Trim();
            context.SaveChanges();
        }

        public void DeleteFactor(int id)
        {
            using var context = new AppDbContext();

            var factor = context.Factor_Types
                .Include(item => item.Notes)
                .FirstOrDefault(item => item.Id == id);

            if (factor == null)
                throw new InvalidOperationException("Фактор не найден.");

            factor.Notes.Clear();

            context.Factor_Types.Remove(factor);
            context.SaveChanges();
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название не может быть пустым.");

            if (name.Trim().Length > 100)
                throw new ArgumentException(
                    "Название не должно превышать 100 символов.");
        }

        private static void ValidateScaleRange(int minValue, int maxValue)
        {
            if (minValue >= maxValue)
            {
                throw new ArgumentException(
                    "Максимальное значение должно быть больше минимального.");
            }
        }
    }
}