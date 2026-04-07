using System.Windows;
using Kanban.Models;
using Kanban.ViewModels;
using Kanban.Views;

namespace Kanban.Services
{
    public class DialogService
    {
        public CardModel ShowBoardEdit()
        {
            var viewModel = new BoardEditViewModel();

            var window = new BoardEditWindow(viewModel)
            {
                Owner = Application.Current.MainWindow
            };

            bool? ok = window.ShowDialog(); //윈도의 창이 닫힌다 ture
            if(ok == true) 
                return viewModel.Result; //닫힐시에 viewModel에 Result 반환
            else
                return null;
        }

        public bool? ShowBoardEditDialog(BoardEditViewModel viewModel) //수정시
        {
            var window = new BoardEditWindow(viewModel)  
            {
                Owner = Application.Current.MainWindow
            };

            return window.ShowDialog();
        }

        public void ShowLogsWindow()
        {
            var viewModel = new LogsViewModel();

            var window = new LogsWindow(viewModel)
            {
                Owner = Application.Current.MainWindow
            };

             window.ShowDialog();
        }

        public void ShowDeletedCardsWindow()
        {
            DeletedCardsWindow window = new DeletedCardsWindow();
            window.Owner = Application.Current.MainWindow;
            window.ShowDialog();
        }

        public void ShowPendingUsersWindow()
        { 
            PendingUsersWindow  window = new PendingUsersWindow();
            window.Owner = Application.Current.MainWindow;
            window.ShowDialog();
        }

        public void ShowBoardViewDialog(CardModel card)
        {
            if (card == null)
                return;

            BoardEditViewModel viewModel = new BoardEditViewModel();
            viewModel.LoadFrom(card);
            viewModel.IsReadOnly = true;

            BoardEditWindow window = new BoardEditWindow(viewModel)
            {
                Owner = Application.Current.MainWindow
            };

            window.ShowDialog();
        }
    }
}