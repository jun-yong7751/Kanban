using KanbanProject.ViewModels;
using System;

namespace KanbanProject.Views
{
	public partial class ArchivePopup : BasePopup
	{
		public ArchivePopup(ArchiveViewModel vm)
		{
			InitializeComponent();
			DataContext = vm;

			Closed += ArchiveWindow_Closed;
		}
		private void ArchiveWindow_Closed(object sender, EventArgs e)
		{
			if (DataContext is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}
}
