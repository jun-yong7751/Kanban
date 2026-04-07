using KanbanProject.ViewModels;
using KanbanProject.Views;

namespace KanbanProject.Services
{
	public class PopupService : IPopupService
	{
		public bool? ShowEditPopup(EditViewModel vm)
		{
			var view = new EditPopup(vm);
			return view.ShowDialog();
		}

		public bool? ShowArchivePopup(ArchiveViewModel vm)
		{
			var view = new ArchivePopup(vm);
			return view.ShowDialog();
		}

		public bool? ShowLogPopup(LogViewModel vm)
		{
			var view = new LogPopup(vm);
			return view.ShowDialog();
		}

		public bool? ShowArchiveSettingsPopup(ArchiveSettingsViewModel vm)
		{
			var view = new ArchiveSettings(vm);
			return view.ShowDialog();
		}
	}

}
