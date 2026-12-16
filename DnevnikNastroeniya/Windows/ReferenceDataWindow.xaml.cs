using System.Windows;
using DnevnikNastroeniya.Services;
using DnevnikNastroeniya.ViewModels;

namespace DnevnikNastroeniya.Windows
{
    public partial class ReferenceDataWindow : Window
    {
        public ReferenceDataWindow(IReferenceDataService service)
        {
            InitializeComponent();
            DataContext = new ReferenceDataViewModel(service);
        }
    }
}