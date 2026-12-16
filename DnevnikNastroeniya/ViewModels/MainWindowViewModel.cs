using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using Microsoft.Win32;
using DnevnikNastroeniya.Models.Statistics;
using System.Windows;
using System.Windows.Input;
using DnevnikNastroeniya.Data;
using DnevnikNastroeniya.Helpers;
using DnevnikNastroeniya.Models;
using DnevnikNastroeniya.Services;
using DnevnikNastroeniya.Windows;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using Microsoft.EntityFrameworkCore;

namespace DnevnikNastroeniya.ViewModels
{
    /// <summary>
    /// Управляет данными главного окна, статистикой, прогнозами и пользовательскими настройками
    /// </summary>
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly int _clientId;
        private readonly IRecordService _recordService;
        private readonly IStatisticsService _statisticsService;
        private readonly IForecastService _forecastService;
        private readonly IUserPreferencesService _preferencesService;
        private readonly IReferenceDataService _referenceDataService;
        private readonly INavigationService _navigationService;
        private bool _isRestoringPreferences;

        private string _userName = string.Empty;
        private string _lastRecordText = "Записей пока нет.";
        private string _searchText = string.Empty;
        private string _statisticsErrorMessage = string.Empty;

        private Record? _selectedRecord;
        private Forecast? _lastForecast;
        private bool _isForecastLoading;

        private DateTime? _statisticsFromDate;
        private DateTime? _statisticsToDate;
        private int _forecastPeriodDays = 7;
        private string _periodForecastText = "Прогноз за период ещё не сформирован.";
        private string _declineRiskText = "Оценка риска ещё не рассчитана.";
        private string _recommendationsText = "Рекомендации появятся после загрузки статистики.";

        public string UserName
        {
            get => _userName;
            set => SetProperty(ref _userName, value);
        }

        public string LastRecordText
        {
            get => _lastRecordText;
            set => SetProperty(ref _lastRecordText, value);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    ApplyFilter();
                    SavePreferences();
                }
            }
        }

        public string StatisticsErrorMessage
        {
            get => _statisticsErrorMessage;
            set => SetProperty(ref _statisticsErrorMessage, value);
        }

        private string _statisticsRecordsCount = "0";
        public string StatisticsRecordsCount
        {
            get => _statisticsRecordsCount;
            /// <summary>
            /// Обновляет значение свойства и уведомляет интерфейс, если значение изменилось
            /// </summary>
            private set => SetProperty(ref _statisticsRecordsCount, value);
        }

        private string _statisticsAverageMood = "—";
        public string StatisticsAverageMood
        {
            get => _statisticsAverageMood;
            /// 
            /// <summary>Обновляет значение свойства и уведомляет интерфейс, если значение изменилось
            /// </summary>
            private set => SetProperty(ref _statisticsAverageMood, value);
        }

        /// 
        /// <summary>Выполняет операцию: new
        /// </summary>
        public ObservableCollection<Record> Records { get; } = new();

        /// <summary>
        /// Выполняет операцию: new
        /// </summary>
        public ObservableCollection<Record> FilteredRecords { get; } = new();

        public Record? SelectedRecord
        {
            get => _selectedRecord;
            set => SetProperty(ref _selectedRecord, value);
        }

        public Forecast? LastForecast
        {
            get => _lastForecast;
            set
            {
                if (SetProperty(ref _lastForecast, value))
                {
                    OnPropertyChanged(nameof(ForecastText));
                    OnPropertyChanged(nameof(ForecastConfidence));
                    OnPropertyChanged(nameof(ForecastState));
                    OnPropertyChanged(nameof(ForecastTargetDate));
                }
            }
        }

        public string ForecastText =>
            LastForecast?.Mood_Forecast ?? "Прогноз пока не сформирован.";

        public string ForecastConfidence =>
            LastForecast == null
                ? "—"
                : LastForecast.Confidence;

        public string ForecastState =>
            LastForecast?.State ?? "Нет данных";

        public string ForecastTargetDate =>
            LastForecast == null
                ? "—"
                : LastForecast.Target_Date.ToString("dd.MM.yyyy");

        public bool IsForecastLoading
        {
            get => _isForecastLoading;
            set
            {
                if (SetProperty(ref _isForecastLoading, value))
                    CommandManager.InvalidateRequerySuggested();
            }
        }

        public DateTime? StatisticsFromDate
        {
            get => _statisticsFromDate;
            set { if (SetProperty(ref _statisticsFromDate, value)) SavePreferences(); }
        }

        public DateTime? StatisticsToDate
        {
            get => _statisticsToDate;
            set { if (SetProperty(ref _statisticsToDate, value)) SavePreferences(); }
        }

        private int _selectedTabIndex;
        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set { if (SetProperty(ref _selectedTabIndex, value)) SavePreferences(); }
        }

        private ISeries[] _dailyMoodSeries = Array.Empty<ISeries>();

        public ISeries[] DailyMoodSeries
        {
            get => _dailyMoodSeries;
            /// <summary>
            /// Обновляет значение свойства и уведомляет интерфейс, если значение изменилось
            /// </summary>
            private set => SetProperty(ref _dailyMoodSeries, value);
        }

        private Axis[] _dailyMoodXAxes = Array.Empty<Axis>();

        public Axis[] DailyMoodXAxes
        {
            get => _dailyMoodXAxes;
            /// 
            /// <summary>Обновляет значение свойства и уведомляет интерфейс, если значение изменилось
            /// </summary>
            private set => SetProperty(ref _dailyMoodXAxes, value);
        }

        private ISeries[] _moodDistributionSeries = Array.Empty<ISeries>();

        public ISeries[] MoodDistributionSeries
        {
            get => _moodDistributionSeries;
            /// <summary>
            /// Обновляет значение свойства и уведомляет интерфейс, если значение изменилось
            /// </summary>
            private set => SetProperty(ref _moodDistributionSeries, value);
        }

        private ISeries[] _factorSeries = Array.Empty<ISeries>();

        public ISeries[] FactorSeries
        {
            get => _factorSeries;
            /// <summary>
            /// Обновляет значение свойства и уведомляет интерфейс, если значение изменилось
            /// </summary>
            private set => SetProperty(ref _factorSeries, value);
        }

        private Axis[] _factorXAxes = Array.Empty<Axis>();

        public Axis[] FactorXAxes
        {
            get => _factorXAxes;
            /// <summary>
            /// Обновляет значение свойства и уведомляет интерфейс, если значение изменилось
            /// </summary>
            private set => SetProperty(ref _factorXAxes, value);
        }

        private ISeries[] _factorAverageMoodSeries = Array.Empty<ISeries>();
        public ISeries[] FactorAverageMoodSeries
        {
            get => _factorAverageMoodSeries;
            /// <summary>
            /// Обновляет значение свойства и уведомляет интерфейс, если значение изменилось
            /// </summary>
            private set => SetProperty(ref _factorAverageMoodSeries, value);
        }

        private Axis[] _factorAverageMoodXAxes = Array.Empty<Axis>();
        public Axis[] FactorAverageMoodXAxes
        {
            get => _factorAverageMoodXAxes;
            /// <summary>
            /// Обновляет значение свойства и уведомляет интерфейс, если значение изменилось
            /// </summary>
            private set => SetProperty(ref _factorAverageMoodXAxes, value);
        }

        private ISeries[] _tagSeries = Array.Empty<ISeries>();
        public ISeries[] TagSeries
        {
            get => _tagSeries;
            /// <summary>
            /// Обновляет значение свойства и уведомляет интерфейс, если значение изменилось
            /// </summary>
            private set => SetProperty(ref _tagSeries, value);
        }

        private Axis[] _tagXAxes = Array.Empty<Axis>();
        public Axis[] TagXAxes
        {
            get => _tagXAxes;
            /// <summary>
            /// Обновляет значение свойства и уведомляет интерфейс, если значение изменилось
            /// </summary>
            private set => SetProperty(ref _tagXAxes, value);
        }

        public ICommand AddRecordCommand { get; }
        public ICommand EditRecordCommand { get; }
        public ICommand DeleteRecordCommand { get; }
        public ICommand GenerateForecastCommand { get; }
        public ICommand RefreshStatisticsCommand { get; }
        public ICommand GeneratePeriodForecastCommand { get; }
        public ICommand ExportReportCommand { get; }
        public int ForecastPeriodDays
        {
            get => _forecastPeriodDays;
            set { if (SetProperty(ref _forecastPeriodDays, Math.Clamp(value, 1, 90))) SavePreferences(); }
        }

        public string PeriodForecastText
        {
            get => _periodForecastText;
            /// <summary>
            /// Обновляет значение свойства и уведомляет интерфейс, если значение изменилось
            /// </summary>
            private set => SetProperty(ref _periodForecastText, value);
        }

        public string DeclineRiskText
        {
            get => _declineRiskText;
            /// <summary>
            /// Обновляет значение свойства и уведомляет интерфейс, если значение изменилось
            /// </summary>
            private set => SetProperty(ref _declineRiskText, value);
        }

        public string RecommendationsText
        {
            get => _recommendationsText;
            /// <summary>
            /// Обновляет значение свойства и уведомляет интерфейс, если значение изменилось
            /// </summary>
            private set => SetProperty(ref _recommendationsText, value);
        }

        public ICommand LogoutCommand { get; }
        public ICommand OpenReferenceDataCommand { get; }
        public ICommand ShowAboutCommand { get; }

        /// <summary>
        /// Управляет данными главного окна, статистикой, прогнозами и пользовательскими настройками
        /// </summary>
        public MainWindowViewModel(
            INavigationService navigationService,
            IRecordService recordService,
            IStatisticsService statisticsService,
            IForecastService forecastService,
            IUserPreferencesService preferencesService,
            IReferenceDataService referenceDataService)
        {
            _navigationService = navigationService;
            _recordService = recordService;
            _statisticsService = statisticsService;
            _forecastService = forecastService;
            _preferencesService = preferencesService;
            _referenceDataService = referenceDataService;

            _clientId = AppState.CurrentClientId;
            UserName = AppState.CurrentUserName;
            RestorePreferences();

            AddRecordCommand = new RelayCommand(_ => AddRecord());
            EditRecordCommand = new RelayCommand(
                _ => EditRecord(),
                _ => SelectedRecord != null);

            DeleteRecordCommand = new RelayCommand(
                _ => DeleteRecord(),
                _ => SelectedRecord != null);

            GenerateForecastCommand = new RelayCommand(
                async _ => await GenerateForecastAsync(),
                _ => !IsForecastLoading);

            RefreshStatisticsCommand = new RelayCommand(
                _ => LoadStatistics());

            GeneratePeriodForecastCommand = new RelayCommand(
                _ => GeneratePeriodForecast());

            ExportReportCommand = new RelayCommand(
                _ => ExportTextReport());

            LogoutCommand = new RelayCommand(_ => Logout());

            OpenReferenceDataCommand = new RelayCommand(_ => OpenReferenceData());
            ShowAboutCommand = new RelayCommand(_ => _navigationService.ShowAbout());

            LoadData();
            LoadLastForecast();
            LoadStatistics();
        }

        /// <summary>
        /// Восстанавливает настройки, сохранённые при предыдущем запуске
        /// </summary>
        private void RestorePreferences()
        {
            _isRestoringPreferences = true;
            try
            {
                var preferences = _preferencesService.Load(_clientId);
                _searchText = preferences.SearchText ?? string.Empty;
                _statisticsFromDate = preferences.StatisticsFromDate;
                _statisticsToDate = preferences.StatisticsToDate;
                _selectedTabIndex = Math.Clamp(preferences.SelectedTabIndex, 0, 3);
                _forecastPeriodDays = Math.Clamp(preferences.ForecastPeriodDays, 1, 90);
                OnPropertyChanged(nameof(SearchText));
                OnPropertyChanged(nameof(StatisticsFromDate));
                OnPropertyChanged(nameof(StatisticsToDate));
                OnPropertyChanged(nameof(SelectedTabIndex));
                OnPropertyChanged(nameof(ForecastPeriodDays));
            }
            finally { _isRestoringPreferences = false; }
        }

        /// <summary>
        /// Сохраняет текущие настройки пользователя
        /// </summary>
        private void SavePreferences()
        {
            if (_isRestoringPreferences || _clientId <= 0) return;
            try
            {
                _preferencesService.Save(_clientId, new UserPreferences
                {
                    SearchText = SearchText,
                    StatisticsFromDate = StatisticsFromDate,
                    StatisticsToDate = StatisticsToDate,
                    SelectedTabIndex = SelectedTabIndex,
                    ForecastPeriodDays = ForecastPeriodDays
                });
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
            }
        }

        /// <summary>
        /// Загружает данные, необходимые для отображения окна
        /// </summary>
        private void LoadData()
        {
            try
            {
                Records.Clear();

                foreach (var record in _recordService.GetRecords(_clientId))
                    Records.Add(record);

                ApplyFilter();

                var lastRecord = Records.FirstOrDefault();

                LastRecordText = lastRecord == null
                    ? "Записей пока нет."
                    : $"Последняя запись: {lastRecord.CreationDate:dd.MM.yyyy}, " +
                      $"настроение: {lastRecord.Mood_Level}.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить записи: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Применяет выбранные условия фильтрации к списку записей
        /// </summary>
        private void ApplyFilter()
        {
            FilteredRecords.Clear();

            var query = Records.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string search = SearchText.Trim();

                query = query.Where(record =>
                    (record.Comment ?? string.Empty)
                        .Contains(search, StringComparison.OrdinalIgnoreCase)
                    || record.Mood_Level.ToString().Contains(search)
                    || (record.Scale?.Name ?? string.Empty)
                        .Contains(search, StringComparison.OrdinalIgnoreCase)
                    || record.Tags.Any(tag =>
                        tag.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                    || record.Factor_Types.Any(factor =>
                        factor.Name.Contains(search, StringComparison.OrdinalIgnoreCase)));
            }

            foreach (var record in query)
                FilteredRecords.Add(record);
        }

        /// <summary>
        /// Выполняет операцию: add record
        /// </summary>
        private void AddRecord()
        {
            var window = new AddRecordWindow(_recordService)
            {
                Owner = Application.Current.MainWindow
            };

            if (window.ShowDialog() == true)
            {
                LoadData();
                LoadStatistics();
            }
        }

        /// <summary>
        /// Сохраняет изменения выбранной дневниковой записи
        /// </summary>
        private void EditRecord()
        {
            if (SelectedRecord == null)
                return;

            try
            {
                var record = _recordService.GetRecord(
                    SelectedRecord.Id,
                    _clientId);

                if (record == null)
                {
                    MessageBox.Show(
                        "Запись не найдена.",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    LoadData();
                    return;
                }

                var window = new AddRecordWindow(_recordService, record)
                {
                    Owner = Application.Current.MainWindow
                };

                if (window.ShowDialog() == true)
                {
                    SelectedRecord = null;
                    LoadData();
                    LoadStatistics();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось открыть запись для редактирования: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Выполняет операцию: delete record
        /// </summary>
        private void DeleteRecord()
        {
            if (SelectedRecord == null)
                return;

            var result = MessageBox.Show(
                "Вы действительно хотите удалить выбранную запись?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                int recordId = SelectedRecord.Id;

                _recordService.DeleteRecord(recordId, _clientId);

                SelectedRecord = null;
                LoadData();
                LoadStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось удалить запись: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Открывает окно управления справочниками
        /// </summary>
        private void OpenReferenceData()
        {
            var window = new ReferenceDataWindow(_referenceDataService)
            {
                Owner = Application.Current.MainWindow
            };

            window.ShowDialog();

            LoadData();
        }

        /// <summary>
        /// Загружает последний сохранённый прогноз пользователя
        /// </summary>
        private void LoadLastForecast()
        {
            try
            {
                LastForecast = _forecastService.GetLatest(_clientId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить прогноз: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Отправляет записи пользователя в DeepSeek, получает прогноз и сохраняет его в базе данных
        /// </summary>
        private async Task GenerateForecastAsync()
        {
            if (_clientId <= 0)
            {
                MessageBox.Show(
                    "Не удалось определить текущего пользователя.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                IsForecastLoading = true;

                LastForecast = await _forecastService.GenerateAsync(_clientId);

                MessageBox.Show(
                    "Прогноз успешно сформирован.",
                    "Готово",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сформировать прогноз:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                IsForecastLoading = false;
            }
        }

        /// <summary>
        /// Формирует прогноз настроения на выбранный период
        /// </summary>
        private void GeneratePeriodForecast()
        {
            try
            {
                var forecast = _statisticsService.GetPeriodForecast(_clientId, ForecastPeriodDays);
                PeriodForecastText = string.Join(Environment.NewLine,
                    forecast.Select(item => $"{item.Date:dd.MM.yyyy} — ожидаемая оценка: {item.PredictedMood:0.00}/10"));
                var risk = _statisticsService.GetDeclineRisk(_clientId);
                DeclineRiskText = $"{risk.ProbabilityPercent}% — {risk.Description}. Расчёт основан на {risk.SampleDays} последних днях с записями.";
            }
            catch (Exception ex)
            {
                PeriodForecastText = "Не удалось построить прогноз: " + ex.Message;
                DeclineRiskText = "Не удалось оценить риск: " + ex.Message;
            }
        }

        /// <summary>
        /// Формирует текстовый отчёт по дневниковым записям и статистике
        /// </summary>
        private void ExportTextReport()
        {
            try
            {
                string report = _statisticsService.BuildTextReport(
                    _clientId, StatisticsFromDate?.Date, StatisticsToDate?.Date);

                var dialog = new SaveFileDialog
                {
                    Title = "Сохранить текстовый отчёт",
                    Filter = "Текстовый файл (*.txt)|*.txt",
                    FileName = $"Отчёт_по_настроению_{DateTime.Now:yyyyMMdd_HHmm}.txt",
                    DefaultExt = ".txt"
                };

                if (dialog.ShowDialog() == true)
                {
                    File.WriteAllText(dialog.FileName, report, System.Text.Encoding.UTF8);
                    MessageBox.Show("Отчёт сохранён.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сформировать отчёт: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Загружает статистику настроения за выбранный период
        /// </summary>
        private void LoadStatistics()
        {
            StatisticsErrorMessage = string.Empty;

            try
            {
                if (_clientId <= 0)
                {
                    StatisticsRecordsCount = "0";
                    StatisticsAverageMood = "—";
                    return;
                }

                if (StatisticsFromDate.HasValue &&
                    StatisticsToDate.HasValue &&
                    StatisticsFromDate.Value.Date > StatisticsToDate.Value.Date)
                {
                    StatisticsErrorMessage =
                        "Начальная дата не может быть позже конечной.";
                    return;
                }

                DateTime? from = StatisticsFromDate?.Date;
                DateTime? to = StatisticsToDate?.Date;

                var dailyStatistics =
                    _statisticsService.GetDailyMoodStatistics(_clientId, from, to);

                var moodStatistics =
                    _statisticsService.GetMoodDistribution(_clientId, from, to);

                var factorStatistics =
                    _statisticsService.GetFactorStatistics(_clientId, from, to);

                var tagStatistics =
                    _statisticsService.GetTagStatistics(_clientId, from, to);

                RecommendationsText = string.Join(Environment.NewLine + Environment.NewLine,
                    _statisticsService.GetRecommendations(_clientId, from, to).Select((item, index) => $"{index + 1}. {item}"));
                try
                {
                    var risk = _statisticsService.GetDeclineRisk(_clientId);
                    DeclineRiskText = $"{risk.ProbabilityPercent}% — {risk.Description}. Расчёт основан на {risk.SampleDays} последних днях с записями.";
                }
                catch (InvalidOperationException)
                {
                    DeclineRiskText = "Недостаточно данных для оценки (нужно минимум три дня с записями).";
                }

                int recordsCount = dailyStatistics.Sum(item => item.RecordsCount);
                StatisticsRecordsCount = recordsCount.ToString();
                StatisticsAverageMood = recordsCount == 0
                    ? "—"
                    : (dailyStatistics.Sum(item => item.AverageMood * item.RecordsCount)
                        / recordsCount).ToString("0.00");

                DailyMoodSeries = new ISeries[]
                {
                    new LineSeries<double>
                    {
                        Name = "Среднее настроение",
                        Values = dailyStatistics
                            .Select(item => item.AverageMood)
                            .ToArray()
                    }
                };

                DailyMoodXAxes = new[]
                {
                    new Axis
                    {
                        Labels = dailyStatistics
                            .Select(item => item.Date.ToString("dd.MM"))
                            .ToArray()
                    }
                };

                MoodDistributionSeries = moodStatistics
                    .Select(item => (ISeries)new PieSeries<double>
                    {
                        Name = item.MoodName,
                        Values = new[] { (double)item.RecordsCount }
                    })
                    .ToArray();

                FactorSeries = new ISeries[]
                {
                    new ColumnSeries<double>
                    {
                        Name = "Количество записей",
                        Values = factorStatistics
                            .Select(item => (double)item.RecordsCount)
                            .ToArray()
                    }
                };

                FactorXAxes = new[]
                {
                    new Axis
                    {
                        Labels = factorStatistics
                            .Select(item => item.FactorName)
                            .ToArray()
                    }
                };

                FactorAverageMoodSeries = new ISeries[]
                {
                    new ColumnSeries<double>
                    {
                        Name = "Средняя оценка настроения",
                        Values = factorStatistics
                            .Select(item => item.AverageMood)
                            .ToArray()
                    }
                };

                FactorAverageMoodXAxes = new[]
                {
                    new Axis
                    {
                        Labels = factorStatistics
                            .Select(item => item.FactorName)
                            .ToArray()
                    }
                };

                TagSeries = new ISeries[]
                {
                    new ColumnSeries<double>
                    {
                        Name = "Количество записей",
                        Values = tagStatistics
                            .Select(item => (double)item.RecordsCount)
                            .ToArray()
                    }
                };

                TagXAxes = new[]
                {
                    new Axis
                    {
                        Labels = tagStatistics
                            .Select(item => item.TagName)
                            .ToArray()
                    }
                };

                if (!dailyStatistics.Any() &&
                    !moodStatistics.Any() &&
                    !factorStatistics.Any() &&
                    !tagStatistics.Any())
                {
                    StatisticsErrorMessage =
                        "За выбранный период пока нет данных для статистики.";
                }
            }
            catch (Exception ex)
            {
                StatisticsErrorMessage =
                    "Не удалось загрузить статистику: " + ex.Message;
            }
        }

        /// <summary>
        /// Завершает текущий сеанс пользователя
        /// </summary>
        private void Logout()
        {

            AppState.CurrentClientId = 0;
            AppState.CurrentUserName = string.Empty;

            _navigationService.NavigateToLogin();
        }
    }
}
