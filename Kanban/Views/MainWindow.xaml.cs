using System.Windows;
using Kanban.ViewModels;
using MahApps.Metro.Controls;

namespace Kanban.Views
{
    /// <summary>
    /// MainWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MainWindow : MetroWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();

            //DataContext -> Ex(Binding Title, Binding AddCardCommand)
            // -> 를 어디서 찾을지-> MainViewModel에서 찾겠다
        }
    }
}