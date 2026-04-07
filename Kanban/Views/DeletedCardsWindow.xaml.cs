using System.Windows;
using Kanban.ViewModels;

namespace Kanban.Views
{
    /// <summary>
    /// DeletedCardsWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class DeletedCardsWindow : Window
    {
        public DeletedCardsWindow()
        {
            InitializeComponent();
            DataContext = new DeletedCardsViewModel();
        }
    }
}
