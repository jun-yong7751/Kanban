using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Kanban.ViewModels;

namespace Kanban.Views
{
    /// <summary>
    /// BoardEditWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class BoardEditWindow : Window
    {
        public BoardEditWindow()
        {
            InitializeComponent();
        }

        public BoardEditWindow(BoardEditViewModel viewModel) : this()
        {
            DataContext = viewModel;
            viewModel.RequestClose += ViewModel_RequestClose;
        }

        private void ViewModel_RequestClose(bool? result)
        {
            DialogResult = result;
            Close();
        }
    }
}
