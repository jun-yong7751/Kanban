using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace KanbanProject.Services
{
	public class DialogService : IDialogService
	{
		public void ShowMessage(string message, string caption)
		{
			MessageBox.Show(message, caption);
		}
		public MessageBoxResult ShowConfirmation(string message, string caption, MessageBoxButton button, MessageBoxImage image)
		{
			return MessageBox.Show(message, caption, button, image);
		}

	}
}
