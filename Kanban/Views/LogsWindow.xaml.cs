using System.Windows;
using Kanban.ViewModels;

namespace Kanban.Views
{
    /// <summary>
    /// LogsWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class LogsWindow : Window
    {
        public LogsWindow()
        {
            InitializeComponent();
        }

        public LogsWindow(LogsViewModel viewModel) : this()
        {
            DataContext = viewModel; //바인딩 대상 지정
            viewModel.RequestClose += ViewModel_RequestClose; //viewModel이 닫아달라시 창 닫기
        }

        private void ViewModel_RequestClose(bool? result)
        {
            DialogResult = result;
            Close();
        }
    }
}
