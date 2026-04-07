using KanbanProject.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace KanbanProject.ViewModels
{
	public class LogViewModel
	{
		public ObservableCollection<CardLog> DisplayLogs { get; }
		public string TitleText { get; }
		public LogViewModel(MainViewModel mainVm)
		{
			TitleText = "전체 로그";
			DisplayLogs = new ObservableCollection<CardLog>(
				mainVm.AllLogs.OrderByDescending(x => x.Time)
			);
		}
	}
}
