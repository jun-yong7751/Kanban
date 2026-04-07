using System.Windows;
using System.Windows.Input;

namespace KanbanProject.Views
{
	public class BasePopup : Window
	{
		public BasePopup()
		{
			this.KeyDown += BasePopup_KeyDown;
		}
		private void BasePopup_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Escape)
			{
				this.DialogResult = false;
				this.Close();
			}
		}
	}
}