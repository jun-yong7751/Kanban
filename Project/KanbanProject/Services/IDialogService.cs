using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace KanbanProject.Services
{
	public interface IDialogService
	{
		void ShowMessage(string message, string caption);
		MessageBoxResult ShowConfirmation(string message, string caption, MessageBoxButton button, MessageBoxImage icon);
	}
}
