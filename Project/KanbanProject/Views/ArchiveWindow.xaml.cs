using System.Windows;
using KanbanProject.ViewModels;

namespace KanbanProject.Views
{
	public partial class ArchiveWindow : Window
	{
		public ArchiveWindow(ArchiveWindowViewModel vm)
		{
			InitializeComponent();
			DataContext = vm;
		}
	}
}
