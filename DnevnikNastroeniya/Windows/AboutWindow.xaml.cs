using System.Windows;
using DnevnikNastroeniya.ViewModels;

namespace DnevnikNastroeniya.Windows;

/// <summary>Отображает сведения о приложении.</summary>
public partial class AboutWindow : Window
{
    /// <summary>Инициализирует окно и связывает запрос закрытия с действием представления.</summary>
    public AboutWindow(AboutViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.CloseRequested += Close;
        Closed += (_, _) => viewModel.CloseRequested -= Close;
    }
}
