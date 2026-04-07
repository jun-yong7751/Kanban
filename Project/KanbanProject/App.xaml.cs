using KanbanProject.Models;
using KanbanProject.Repository;
using KanbanProject.Services;
using KanbanProject.ViewModels;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Documents;

namespace KanbanProject
{
    public partial class App : Application
    {
		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);

			IDialogService dialogService = new DialogService();
			IPopupService popupService = new PopupService();
			ICardSortService cardSortService = new CardSortService();
			ICardFilterService cardFilterService = new CardFilterService();
			ICardService cardService = new CardService();
			ISettingsRepository appSettingRepository = new AppSettingRepository();
			IBoardRepository fileRepository = new FileRepository();

			var mainVm = new MainViewModel(fileRepository, appSettingRepository, popupService, dialogService, cardSortService, cardFilterService, cardService);
			var window = new MainWindow();

			window.DataContext = mainVm;
			window.Show();
		}
	}
}
