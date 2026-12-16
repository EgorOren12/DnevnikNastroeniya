using DnevnikNastroeniya.Commands;
using DnevnikNastroeniya.Data;
using DnevnikNastroeniya.Helpers;
using DnevnikNastroeniya.Models;
using DnevnikNastroeniya.Services;
using DnevnikNastroeniya.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DnevnikNastroeniya.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddRecordWindow.xaml
    /// </summary>
    public partial class AddRecordWindow : Window
    {

        public AddRecordWindow(IRecordService recordService, Record? recordToEdit = null)
        {
            InitializeComponent();

            var viewModel = new AddRecordViewModel(recordService, recordToEdit);

            viewModel.CloseRequested += success =>
            {
                DialogResult = success;
                Close();
            };

            DataContext = viewModel;
        }
    }
}

