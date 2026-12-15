using System.Windows;
using DnevnikNastroeniya.Services;
using DnevnikNastroeniya.ViewModels;

namespace DnevnikNastroeniya.Windows
{
    public partial class ReferenceDataWindow : Window
    {
        public ReferenceDataWindow()
        {
            InitializeComponent();

            IReferenceDataService service = new ReferenceDataService();

            DataContext = new ReferenceDataViewModel(service);
        }
    }
}