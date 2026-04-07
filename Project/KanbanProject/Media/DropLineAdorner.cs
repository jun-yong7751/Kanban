using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace KanbanProject.Media
{
	public class DropLineAdorner : Adorner
	{
		private double _yOffset;
		private Pen _pen;
		public DropLineAdorner(UIElement adornedElement, double yOffset)
			: base(adornedElement)
		{
			_yOffset = yOffset;
			_pen = new Pen(Brushes.DeepSkyBlue, 5);
			_pen.Freeze();
			IsHitTestVisible = false;
		}
		public void Update(double yOffset)
		{
			_yOffset = yOffset;
			InvalidateVisual();
		}
		protected override void OnRender(DrawingContext dc)
		{
			var width = AdornedElement.RenderSize.Width;
			dc.DrawLine(_pen, new Point(0, _yOffset), new Point(width, _yOffset));
		}
	}
}