using KanbanProject.ViewModels;

namespace KanbanProject.Services
{
	public interface IPopupService
	{
		bool? ShowEditPopup(EditViewModel vm);
		bool? ShowArchivePopup(ArchiveViewModel vm);
		bool? ShowLogPopup(LogViewModel vm);
		bool? ShowArchiveSettingsPopup(ArchiveSettingsViewModel vm);
	}

}