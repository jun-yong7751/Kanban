using KanbanProject.Models;
using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace KanbanProject.Converters
{
	public class DeadlineToColorConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is DeadlineLevel level)
			{
				switch (level)
				{
					case DeadlineLevel.Overdue: return Brushes.Black;
					case DeadlineLevel.Today: return Brushes.Red;
					case DeadlineLevel.Soon: return Brushes.Orange;
					case DeadlineLevel.Near: return Brushes.Gold;
					default: return Brushes.LightGreen;
				}
			}
			return Brushes.Transparent;
		}
		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
			=> throw new NotImplementedException();
	}
}
