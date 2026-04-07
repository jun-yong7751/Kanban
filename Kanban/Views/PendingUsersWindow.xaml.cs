using System.Windows;
using Kanban.ViewModels;

namespace Kanban.Views
{
    /// <summary>
    /// PendingUsersWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class PendingUsersWindow : Window
    {
        public PendingUsersWindow()
        {
            InitializeComponent();
            DataContext = new PendingUsersViewModel();
        }
    }
}
