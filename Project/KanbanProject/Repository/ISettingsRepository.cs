using KanbanProject.Models;

namespace KanbanProject.Repository
{
	public interface ISettingsRepository
	{
		AppSettings Load();
		void Save(AppSettings data);
	}
}
