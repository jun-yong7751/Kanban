using KanbanProject.Models;
using KanbanProject.ViewModels;

namespace KanbanProject.Views
{
	public partial class EditPopup : BasePopup
	{
		public BoardCard EditingCard =>
			(DataContext as EditViewModel)?.EditingCard;
		public EditPopup(EditViewModel vm)
		{
			InitializeComponent();

			if (vm != null)
			{
				vm.RequestClose += result =>
				{
					DialogResult = result;
					Close();
				};
				DataContext = vm;
			}
		}
	}
}
