
using DnevnikNastroeniya.Data;
using DnevnikNastroeniya.Helpers;
using DnevnikNastroeniya.Models;
using DnevnikNastroeniya.Services;
using DnevnikNastroeniya.Windows;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace DnevnikNastroeniya.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly RecordService _recordService = new();

        private string _userName = string.Empty;
        private string _lastRecordText = "У вас пока нет записей.";
        private string _searchText = string.Empty;
        private ObservableCollection<Record> _records = new();
        private ObservableCollection<Record> _filteredRecords = new();
        private Forecast? _lastForecast;
        private bool _isForecastLoading;
        private Record? _selectedRecord;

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
        public Record? SelectedRecord
        {
            get => _selectedRecord;
            set
            {
                if (SetProperty(ref _selectedRecord, value))
                    CommandManager.InvalidateRequerySuggested();
            }
        }

        public ObservableCollection<Record> Records
        {
            get => _records;
            set
            {
                if (SetProperty(ref _records, value))
                    ApplyFilter();
            }
        }

        public ObservableCollection<Record> FilteredRecords
        {
            get => _filteredRecords;
            set => SetProperty(ref _filteredRecords, value);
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
                }
            }
        }

        public bool IsForecastLoading
        {
            get => _isForecastLoading;
            set
            {
                if (SetProperty(ref _isForecastLoading, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public string ForecastText =>
            LastForecast?.Mood_Forecast ?? "Прогноз пока не сформирован.";

        public string ForecastConfidence =>
            LastForecast == null
                ? string.Empty
                : $"Уверенность: {LastForecast.Confidence}%";

        public string ForecastState =>
            LastForecast?.State ?? string.Empty;

        public ICommand AddRecordCommand { get; }
        public ICommand EditRecordCommand { get; }
        public ICommand DeleteRecordCommand { get; }
        public ICommand GenerateForecastCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainWindowViewModel()
        {
            UserName = AppState.CurrentUserName;

            AddRecordCommand = new RelayCommand(
                _ => AddRecord());

            EditRecordCommand = new RelayCommand(
                _ => EditRecord(SelectedRecord),
                _ => SelectedRecord != null);

            DeleteRecordCommand = new RelayCommand(
                _ => DeleteRecord(SelectedRecord),
                _ => SelectedRecord != null);

            GenerateForecastCommand = new RelayCommand(
                async _ => await GenerateForecast(),
                _ => !IsForecastLoading);

            LogoutCommand = new RelayCommand(
                _ => Logout());

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                if (AppState.CurrentClientId <= 0)
                {
                    Records.Clear();
                    FilteredRecords.Clear();
                    LastRecordText = "Пользователь не авторизован.";
                    LastForecast = null;
                    return;
                }

                var allRecords = _recordService.GetRecords(
                    AppState.CurrentClientId);

                Records = new ObservableCollection<Record>(allRecords);

                var lastRecord = allRecords.FirstOrDefault();

                LastRecordText = lastRecord == null
                    ? "У вас пока нет записей."
                    : $"Настроение: {lastRecord.Mood_Level} | {lastRecord.Comment}";

                LoadLastForecast();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить данные:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void LoadLastForecast()
        {
            try
            {
                using var context = new AppDbContext();

                LastForecast = context.Forecasts
                    .AsNoTracking()
                    .Include(f => f.Note)
                    .Where(f =>
                        f.Note != null &&
                        f.Note.IdClient == AppState.CurrentClientId)
                    .OrderByDescending(f => f.CreationDate)
                    .FirstOrDefault();
            }
            catch (Exception ex)
            {
                LastForecast = null;

                MessageBox.Show(
                    "Не удалось загрузить прогноз:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private void ApplyFilter()
        {
            string search = SearchText.Trim();

            var result = Records.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                result = result.Where(record =>
                    (record.Comment ?? string.Empty)
                        .Contains(search, StringComparison.OrdinalIgnoreCase)
                    ||
                    record.Mood_Level.ToString()
                        .Contains(search, StringComparison.OrdinalIgnoreCase)
                    ||
                    (record.Scale?.Name ?? string.Empty)
                        .Contains(search, StringComparison.OrdinalIgnoreCase)
                    ||
                    record.Tags.Any(tag =>
                        tag.Name.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase))
                    ||
                    record.Factor_Types.Any(factor =>
                        factor.Name.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase)));
            }

            FilteredRecords = new ObservableCollection<Record>(
                result.OrderByDescending(r => r.CreationDate)
                      .ThenByDescending(r => r.TimeOfCreation));
        }

        private void AddRecord()
        {
            try
            {
                var window = new AddRecordWindow();

                if (Application.Current.MainWindow != null)
                    window.Owner = Application.Current.MainWindow;

                if (window.ShowDialog() == true)
                    LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось открыть окно добавления записи:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void EditRecord(Record? selectedRecord)
        {
            if (selectedRecord == null)
            {
                MessageBox.Show(
                    "Сначала выберите запись для редактирования.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            try
            {
                var record = _recordService.GetRecord(
                    selectedRecord.Id,
                    AppState.CurrentClientId);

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

                var window = new AddRecordWindow(record);

                if (Application.Current.MainWindow != null)
                    window.Owner = Application.Current.MainWindow;

                if (window.ShowDialog() == true)
                    LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось открыть запись для редактирования:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void DeleteRecord(Record? selectedRecord)
        {
            if (selectedRecord == null)
            {
                MessageBox.Show(
                    "Сначала выберите запись для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            var answer = MessageBox.Show(
                "Вы действительно хотите удалить выбранную запись?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (answer != MessageBoxResult.Yes)
                return;

            try
            {
                _recordService.DeleteRecord(
                    selectedRecord.Id,
                    AppState.CurrentClientId);

                LoadData();

                MessageBox.Show(
                    "Запись успешно удалена.",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось удалить запись:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private async Task GenerateForecast()
        {
            if (AppState.CurrentClientId <= 0)
                return;

            IsForecastLoading = true;

            try
            {
                IForecastStrategy forecastService =
                    new NeuralForecastService();

                LastForecast = await forecastService.GenerateForecastAsync(
                    AppState.CurrentClientId);

                MessageBox.Show(
                    "Прогноз успешно сформирован!",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (HttpRequestException)
            {
                MessageBox.Show(
                    "Не удалось подключиться к API DeepSeek. " +
                    "Проверьте интернет-соединение и настройки API.",
                    "Ошибка API",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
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

        private void Logout()
        {
            var loginWindow = new LoginWindow();

            Application.Current.MainWindow = loginWindow;
            loginWindow.Show();

            foreach (Window window in Application.Current.Windows
                         .Cast<Window>()
                         .Where(window => window != loginWindow)
                         .ToList())
            {
                window.Close();
            }

            AppState.CurrentClientId = 0;
            AppState.CurrentUserName = string.Empty;
        }
    }
}
