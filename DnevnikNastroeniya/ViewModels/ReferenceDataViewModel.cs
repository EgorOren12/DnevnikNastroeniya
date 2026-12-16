using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using DnevnikNastroeniya.Helpers;
using DnevnikNastroeniya.Models;
using DnevnikNastroeniya.Services;

namespace DnevnikNastroeniya.ViewModels
{
    public class ReferenceDataViewModel : ViewModelBase
    {
        private readonly IReferenceDataService _service;

        private Tag? _selectedTag;
        private Mood_Scale? _selectedMoodScale;
        private Factor_Type? _selectedFactor;

        private string _tagName = string.Empty;
        private string _scaleName = string.Empty;
        private string _scaleMinValue = "1";
        private string _scaleMaxValue = "10";
        private string _factorName = string.Empty;

        private string _errorMessage = string.Empty;
        private string _statusMessage = string.Empty;

        public ObservableCollection<Tag> Tags { get; } = new();
        public ObservableCollection<Mood_Scale> MoodScales { get; } = new();
        public ObservableCollection<Factor_Type> Factors { get; } = new();

        public Tag? SelectedTag
        {
            get => _selectedTag;
            set
            {
                if (SetProperty(ref _selectedTag, value) && value != null)
                {
                    TagName = value.Name;
                    StatusMessage = string.Empty;
                    ErrorMessage = string.Empty;
                }
            }
        }

        public Mood_Scale? SelectedMoodScale
        {
            get => _selectedMoodScale;
            set
            {
                if (SetProperty(ref _selectedMoodScale, value) && value != null)
                {
                    ScaleName = value.Name;
                    ScaleMinValue = value.Min_Value.ToString();
                    ScaleMaxValue = value.Max_Value.ToString();
                    StatusMessage = string.Empty;
                    ErrorMessage = string.Empty;
                }
            }
        }

        public Factor_Type? SelectedFactor
        {
            get => _selectedFactor;
            set
            {
                if (SetProperty(ref _selectedFactor, value) && value != null)
                {
                    FactorName = value.Name;
                    StatusMessage = string.Empty;
                    ErrorMessage = string.Empty;
                }
            }
        }

        public string TagName
        {
            get => _tagName;
            set => SetProperty(ref _tagName, value);
        }

        public string ScaleName
        {
            get => _scaleName;
            set => SetProperty(ref _scaleName, value);
        }

        public string ScaleMinValue
        {
            get => _scaleMinValue;
            set => SetProperty(ref _scaleMinValue, value);
        }

        public string ScaleMaxValue
        {
            get => _scaleMaxValue;
            set => SetProperty(ref _scaleMaxValue, value);
        }

        public string FactorName
        {
            get => _factorName;
            set => SetProperty(ref _factorName, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand AddTagCommand { get; }
        public ICommand UpdateTagCommand { get; }
        public ICommand DeleteTagCommand { get; }

        public ICommand AddMoodScaleCommand { get; }
        public ICommand UpdateMoodScaleCommand { get; }
        public ICommand DeleteMoodScaleCommand { get; }

        public ICommand AddFactorCommand { get; }
        public ICommand UpdateFactorCommand { get; }
        public ICommand DeleteFactorCommand { get; }

        public ReferenceDataViewModel(IReferenceDataService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));

            AddTagCommand = new RelayCommand(_ => AddTag());
            UpdateTagCommand = new RelayCommand(
                _ => UpdateTag(),
                _ => SelectedTag != null);
            DeleteTagCommand = new RelayCommand(
                _ => DeleteTag(),
                _ => SelectedTag != null);

            AddMoodScaleCommand = new RelayCommand(_ => AddMoodScale());
            UpdateMoodScaleCommand = new RelayCommand(
                _ => UpdateMoodScale(),
                _ => SelectedMoodScale != null);
            DeleteMoodScaleCommand = new RelayCommand(
                _ => DeleteMoodScale(),
                _ => SelectedMoodScale != null);

            AddFactorCommand = new RelayCommand(_ => AddFactor());
            UpdateFactorCommand = new RelayCommand(
                _ => UpdateFactor(),
                _ => SelectedFactor != null);
            DeleteFactorCommand = new RelayCommand(
                _ => DeleteFactor(),
                _ => SelectedFactor != null);

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                Tags.Clear();
                foreach (var tag in _service.GetTags())
                    Tags.Add(tag);

                MoodScales.Clear();
                foreach (var scale in _service.GetMoodScales())
                    MoodScales.Add(scale);

                Factors.Clear();
                foreach (var factor in _service.GetFactors())
                    Factors.Add(factor);

                ErrorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = "Не удалось загрузить справочники: " + InputValidator.GetSafeErrorMessage(ex);
            }
        }

        private void AddTag()
        {
            ExecuteAction(() =>
            {
                _service.AddTag(TagName);
                TagName = string.Empty;
                LoadData();
            }, "Тег успешно добавлен.");
        }

        private void UpdateTag()
        {
            if (SelectedTag == null)
                return;

            int id = SelectedTag.Id;

            ExecuteAction(() =>
            {
                _service.UpdateTag(id, TagName);
                SelectedTag = null;
                TagName = string.Empty;
                LoadData();
            }, "Тег успешно изменён.");
        }

        private void DeleteTag()
        {
            if (SelectedTag == null)
                return;

            int id = SelectedTag.Id;

            ExecuteAction(() =>
            {
                _service.DeleteTag(id);
                SelectedTag = null;
                TagName = string.Empty;
                LoadData();
            }, "Тег успешно удалён.");
        }

        private void AddMoodScale()
        {
            if (!TryReadScaleRange(out int min, out int max))
                return;

            ExecuteAction(() =>
            {
                _service.AddMoodScale(ScaleName, min, max);
                ClearScaleFields();
                LoadData();
            }, "Шкала настроения успешно добавлена.");
        }

        private void UpdateMoodScale()
        {
            if (SelectedMoodScale == null)
                return;

            if (!TryReadScaleRange(out int min, out int max))
                return;

            int id = SelectedMoodScale.Id;

            ExecuteAction(() =>
            {
                _service.UpdateMoodScale(id, ScaleName, min, max);
                SelectedMoodScale = null;
                ClearScaleFields();
                LoadData();
            }, "Шкала настроения успешно изменена.");
        }

        private void DeleteMoodScale()
        {
            if (SelectedMoodScale == null)
                return;

            int id = SelectedMoodScale.Id;

            ExecuteAction(() =>
            {
                _service.DeleteMoodScale(id);
                SelectedMoodScale = null;
                ClearScaleFields();
                LoadData();
            }, "Шкала настроения успешно удалена.");
        }

        private void AddFactor()
        {
            ExecuteAction(() =>
            {
                _service.AddFactor(FactorName);
                FactorName = string.Empty;
                LoadData();
            }, "Фактор успешно добавлен.");
        }

        private void UpdateFactor()
        {
            if (SelectedFactor == null)
                return;

            int id = SelectedFactor.Id;

            ExecuteAction(() =>
            {
                _service.UpdateFactor(id, FactorName);
                SelectedFactor = null;
                FactorName = string.Empty;
                LoadData();
            }, "Фактор успешно изменён.");
        }

        private void DeleteFactor()
        {
            if (SelectedFactor == null)
                return;

            int id = SelectedFactor.Id;

            ExecuteAction(() =>
            {
                _service.DeleteFactor(id);
                SelectedFactor = null;
                FactorName = string.Empty;
                LoadData();
            }, "Фактор успешно удалён.");
        }

        private bool TryReadScaleRange(out int min, out int max)
        {
            min = 0;
            max = 0;

            if (!int.TryParse(ScaleMinValue, NumberStyles.Integer,
                    CultureInfo.CurrentCulture, out min))
            {
                ErrorMessage = "Минимальное значение должно быть целым числом.";
                return false;
            }

            if (!int.TryParse(ScaleMaxValue, NumberStyles.Integer,
                    CultureInfo.CurrentCulture, out max))
            {
                ErrorMessage = "Максимальное значение должно быть целым числом.";
                return false;
            }

            if (min >= max)
            {
                ErrorMessage =
                    "Максимальное значение должно быть больше минимального.";
                return false;
            }

            return true;
        }

        private void ClearScaleFields()
        {
            ScaleName = string.Empty;
            ScaleMinValue = "1";
            ScaleMaxValue = "10";
        }

        private void ExecuteAction(Action action, string successMessage)
        {
            try
            {
                ErrorMessage = string.Empty;
                StatusMessage = string.Empty;

                action();

                StatusMessage = successMessage;
            }
            catch (Exception ex)
            {
                ErrorMessage = InputValidator.GetSafeErrorMessage(ex);
            }
        }
    }
}