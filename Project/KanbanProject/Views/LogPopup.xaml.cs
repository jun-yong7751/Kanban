using KanbanProject.ViewModels;

namespace KanbanProject.Views
{
	public partial class LogPopup : BasePopup
	{
		public LogPopup(LogViewModel vm)
		{
			InitializeComponent();
			DataContext = vm;
		}
	}
}