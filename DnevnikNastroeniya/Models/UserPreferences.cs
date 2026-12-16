namespace DnevnikNastroeniya.Models;

/// <summary>
/// Хранит настройки интерфейса и параметры последнего сеанса пользователя
/// </summary>
public sealed class UserPreferences
{
    public string SearchText { get; set; } = string.Empty;
    public DateTime? StatisticsFromDate { get; set; }
    public DateTime? StatisticsToDate { get; set; }
    public int SelectedTabIndex { get; set; }
    public int ForecastPeriodDays { get; set; } = 7;
}
