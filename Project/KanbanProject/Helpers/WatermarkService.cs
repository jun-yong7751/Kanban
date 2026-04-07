using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace KanbanProject.Helpers
{
	public static class WatermarkService
	{
		public static readonly DependencyProperty WatermarkProperty =
			DependencyProperty.RegisterAttached(
				"Watermark",
				typeof(string),
				typeof(WatermarkService),
				new FrameworkPropertyMetadata(string.Empty));

		public static void SetWatermark(DependencyObject obj, string value)
			=> obj.SetValue(WatermarkProperty, value);

		public static string GetWatermark(DependencyObject obj)
			=> (string)obj.GetValue(WatermarkProperty);
	}

}
