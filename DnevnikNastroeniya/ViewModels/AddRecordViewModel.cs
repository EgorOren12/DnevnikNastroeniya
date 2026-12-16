using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using DnevnikNastroeniya.Helpers;
using DnevnikNastroeniya.Models;
using DnevnikNastroeniya.Services;

namespace DnevnikNastroeniya.ViewModels
{
    /// <summary>
    /// Обрабатывает создание и редактирование дневниковых записей
    /// </summary>
    public class AddRecordViewModel : ViewModelBase
    {
        private readonly IRecordService _recordService;
        private readonly int _clientId;
        private readonly Record? _recordToEdit;

        private DateTime? _recordDate = DateTime.Today;
        /// <summary>
        /// Возвращает текстовое представление объекта
        /// </summary>
        private string _recordTime = DateTime.Now.ToString("HH:mm:ss");
        private Mood_Scale? _selectedMoodScale;
        private string _moodLevel = string.Empty;
        private string _comment = string.Empty;
        private string _windowTitle = "Добавление записи";
        private string _saveButtonText = "Сохранить запись";
        private string _errorMessage = string.Empty;

        /// <summary>
        /// Выполняет операцию: new
        /// </summary>
        public ObservableCollection<Mood_Scale> MoodScales { get; } = new();

        /// <summary>
        /// Выполняет операцию: new
        /// </summary>
        public ObservableCollection<SelectableItemViewModel<Tag>> Tags { get; } = new();

        /// <summary>
        /// Выполняет операцию: new
        /// </summary>
        public ObservableCollection<SelectableItemViewModel<Factor_Type>> Factors { get; } = new();

        public DateTime? RecordDate
        {
            get => _recordDate;
            set => SetProperty(ref _recordDate, value);
        }

        public string RecordTime
        {
            get => _recordTime;
            set => SetProperty(ref _recordTime, value);
        }

        public Mood_Scale? SelectedMoodScale
        {
            get => _selectedMoodScale;
            set => SetProperty(ref _selectedMoodScale, value);
        }

        public string MoodLevel
        {
            get => _moodLevel;
            set => SetProperty(ref _moodLevel, value);
        }

        public string Comment
        {
            get => _comment;
            set => SetProperty(ref _comment, value);
        }

        public string WindowTitle
        {
            get => _windowTitle;
            set => SetProperty(ref _windowTitle, value);
        }

        public string SaveButtonText
        {
            get => _saveButtonText;
            set => SetProperty(ref _saveButtonText, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand SaveCommand { get; }

        public event Action<bool>? CloseRequested;

        /// <summary>
        /// Обрабатывает создание и редактирование дневниковых записей
        /// </summary>
        public AddRecordViewModel(IRecordService recordService, Record? recordToEdit = null)
        {
            _recordService = recordService ?? throw new ArgumentNullException(nameof(recordService));
            _clientId = AppState.CurrentClientId;
            _recordToEdit = recordToEdit;

            SaveCommand = new RelayCommand(_ => Save());

            LoadReferenceData();

            if (_recordToEdit != null)
            {
                LoadRecordForEditing(_recordToEdit);
            }
        }

        /// <summary>
        /// Загружает данные справочников из базы данных
        /// </summary>
        private void LoadReferenceData()
        {
            try
            {
                MoodScales.Clear();
                foreach (var scale in _recordService.GetMoodScales())
                    MoodScales.Add(scale);

                Tags.Clear();
                foreach (var tag in _recordService.GetTags())
                {
                    Tags.Add(new SelectableItemViewModel<Tag>(
                        tag,
                        tag.Name));
                }

                Factors.Clear();
                foreach (var factor in _recordService.GetFactors())
                {
                    Factors.Add(new SelectableItemViewModel<Factor_Type>(
                        factor,
                        factor.Name));
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Не удалось загрузить справочники: " +
                    InputValidator.GetSafeErrorMessage(ex);
            }
        }

        /// <summary>
        /// Загружает выбранную запись для редактирования
        /// </summary>
        private void LoadRecordForEditing(Record record)
        {
            WindowTitle = "Редактирование записи";
            SaveButtonText = "Сохранить изменения";

            RecordDate = record.CreationDate.Date;
            RecordTime = record.TimeOfCreation.ToString("HH:mm:ss");
            MoodLevel = record.Mood_Level.ToString(CultureInfo.InvariantCulture);
            Comment = record.Comment;
            SelectedMoodScale = MoodScales.FirstOrDefault(
                scale => scale.Id == record.IdScale);

            var selectedTagIds = record.Tags
                .Select(tag => tag.Id)
                .ToHashSet();

            foreach (var tag in Tags)
                tag.IsSelected = selectedTagIds.Contains(tag.Item.Id);

            var selectedFactorIds = record.Factor_Types
                .Select(factor => factor.Id)
                .ToHashSet();

            foreach (var factor in Factors)
                factor.IsSelected = selectedFactorIds.Contains(factor.Item.Id);
        }

        /// <summary>
        /// Сохраняет текущие данные
        /// </summary>
        private void Save()
        {
            ErrorMessage = string.Empty;

            if (_clientId <= 0)
            {
                ErrorMessage = "Не удалось определить текущего пользователя";
                return;
            }

            if (RecordDate == null)
            {
                ErrorMessage = "Укажите дату записи";
                return;
            }

            if (!TimeOnly.TryParse(
                    RecordTime,
                    CultureInfo.CurrentCulture,
                    DateTimeStyles.None,
                    out TimeOnly parsedTime))
            {
                ErrorMessage = "Укажите время в формате ЧЧ:ММ";
                return;
            }

            if (SelectedMoodScale == null)
            {
                ErrorMessage = "Выберите шкалу настроения";
                return;
            }

            if ((Comment ?? string.Empty).Length > 2000)
            {
                ErrorMessage = "Комментарий не должен превышать 2000 символов.";
                return;
            }

            if (!int.TryParse(MoodLevel, out int moodLevel))
            {
                ErrorMessage = "Укажите числовой уровень настроения";
                return;
            }

            if (moodLevel < SelectedMoodScale.Min_Value ||
                moodLevel > SelectedMoodScale.Max_Value)
            {
                ErrorMessage =
                    $"Уровень настроения должен быть от {SelectedMoodScale.Min_Value} до {SelectedMoodScale.Max_Value}.";
                return;
            }

            try
            {
                var record = new Record
                {
                    CreationDate = RecordDate.Value.Date,
                    TimeOfCreation = parsedTime,
                    Mood_Level = moodLevel,
                    Comment = Comment ?? string.Empty,
                    DateOfCreationNote = DateTime.Now,
                    IdClient = _clientId,
                    IdScale = SelectedMoodScale.Id,
                    Tags = Tags
                        .Where(item => item.IsSelected)
                        .Select(item => item.Item)
                        .ToList(),
                    Factor_Types = Factors
                        .Where(item => item.IsSelected)
                        .Select(item => item.Item)
                        .ToList()
                };

                if (_recordToEdit == null)
                {
                    _recordService.AddRecord(record);
                }
                else
                {
                    record.Id = _recordToEdit.Id;
                    record.DateOfCreationNote = _recordToEdit.DateOfCreationNote;

                    _recordService.UpdateRecord(record, _clientId);
                }

                CloseRequested?.Invoke(true);
            }
            catch (Exception ex)
            {
                ErrorMessage = "Не удалось сохранить запись: " +
                    InputValidator.GetSafeErrorMessage(ex);
            }
        }
    }
}