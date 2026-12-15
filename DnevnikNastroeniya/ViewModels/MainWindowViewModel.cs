using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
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
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly int _clientId;
        private readonly RecordService _recordService = new();
        private readonly StatisticsService _statisticsService = new();
        private readonly INavigationService _navigationService;

        private string _userName = string.Empty;
        private string _lastRecordText = "Записей пока нет.";
        private string _searchText = string.Empty;
        private string _statisticsErrorMessage = string.Empty;

        private Record? _selectedRecord;
        private Forecast? _lastForecast;
        private bool _isForecastLoading;

        private DateTime? _statisticsFromDate;
        private DateTime? _statisticsToDate;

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
                    ApplyFilter();
            }
        }

        public string StatisticsErrorMessage
        {
            get => _statisticsErrorMessage;
            set => SetProperty(ref _statisticsErrorMessage, value);
        }

        public ObservableCollection<Record> Records { get; } = new();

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
            set => SetProperty(ref _statisticsFromDate, value);
        }

        public DateTime? StatisticsToDate
        {
            get => _statisticsToDate;
            set => SetProperty(ref _statisticsToDate, value);
        }

        private ISeries[] _dailyMoodSeries = Array.Empty<ISeries>();

        public ISeries[] DailyMoodSeries
        {
            get => _dailyMoodSeries;
            private set => SetProperty(ref _dailyMoodSeries, value);
        }

        private Axis[] _dailyMoodXAxes = Array.Empty<Axis>();

        public Axis[] DailyMoodXAxes
        {
            get => _dailyMoodXAxes;
            private set => SetProperty(ref _dailyMoodXAxes, value);
        }

        private ISeries[] _moodDistributionSeries = Array.Empty<ISeries>();

        public ISeries[] MoodDistributionSeries
        {
            get => _moodDistributionSeries;
            private set => SetProperty(ref _moodDistributionSeries, value);
        }

        private ISeries[] _factorSeries = Array.Empty<ISeries>();

        public ISeries[] FactorSeries
        {
            get => _factorSeries;
            private set => SetProperty(ref _factorSeries, value);
        }

        private Axis[] _factorXAxes = Array.Empty<Axis>();

        public Axis[] FactorXAxes
        {
            get => _factorXAxes;
            private set => SetProperty(ref _factorXAxes, value);
        }

        public ICommand AddRecordCommand { get; }
        public ICommand EditRecordCommand { get; }
        public ICommand DeleteRecordCommand { get; }
        public ICommand GenerateForecastCommand { get; }
        public ICommand RefreshStatisticsCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand OpenReferenceDataCommand { get; }

        public MainWindowViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;

            _clientId = AppState.CurrentClientId;
            UserName = AppState.CurrentUserName;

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

            LogoutCommand = new RelayCommand(_ => Logout());

            OpenReferenceDataCommand = new RelayCommand(_ => OpenReferenceData());

            LoadData();
            LoadLastForecast();
            LoadStatistics();
        }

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

        private void AddRecord()
        {
            var window = new AddRecordWindow
            {
                Owner = Application.Current.MainWindow
            };

            if (window.ShowDialog() == true)
            {
                LoadData();
                LoadStatistics();
            }
        }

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

                var window = new AddRecordWindow(record)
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

        private void OpenReferenceData()
        {
            var window = new ReferenceDataWindow
            {
                Owner = Application.Current.MainWindow
            };

            window.ShowDialog();

            LoadData();
        }

        private void LoadLastForecast()
        {
            try
            {
                using var context = new AppDbContext();

                LastForecast = context.Forecasts
                    .Include(forecast => forecast.Note)
                    .Where(forecast =>
                        forecast.Note != null &&
                        forecast.Note.IdClient == _clientId)
                    .OrderByDescending(forecast => forecast.CreationDate)
                    .FirstOrDefault();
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

                IForecastStrategy forecastStrategy = new NeuralForecastService();

                LastForecast = await forecastStrategy.GenerateForecastAsync(_clientId);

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

        private void LoadStatistics()
        {
            StatisticsErrorMessage = string.Empty;

            try
            {
                if (_clientId <= 0)
                    return;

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

                if (!dailyStatistics.Any() &&
                    !moodStatistics.Any() &&
                    !factorStatistics.Any())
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

        private void Logout()
        {

            AppState.CurrentClientId = 0;
            AppState.CurrentUserName = string.Empty;

            _navigationService.NavigateToLogin();
        }
    }
}