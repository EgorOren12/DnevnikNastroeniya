using System.Windows.Input;
using DnevnikNastroeniya.Helpers;

namespace DnevnikNastroeniya.ViewModels;

/// <summary>
/// Предоставляет данные и команды окна «О программе»
/// </summary>
public class AboutViewModel : ViewModelBase
{
    /// <summary>
    /// Возникает, когда пользователь запрашивает закрытие окна
    /// </summary>
    public event Action? CloseRequested;

    /// <summary>
    /// Команда закрытия окна
    /// </summary>
    public ICommand CloseCommand { get; }

    /// <summary>
    /// Создаёт модель представления окна «О программе»
    /// </summary>
    public AboutViewModel()
    {
        CloseCommand = new RelayCommand(_ => CloseRequested?.Invoke());
    }
}
