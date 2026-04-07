using KanbanProject.ViewModels;
namespace KanbanProject.Views
{
	public partial class ArchiveSettings : BasePopup
	{
		public ArchiveSettings(ArchiveSettingsViewModel vm)
		{
			InitializeComponent();
			DataContext = vm;

			vm.RequestClose += result =>
			{
				DialogResult = result;
				Close();
			};
		}
	}
}
