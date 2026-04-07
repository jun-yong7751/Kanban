using KanbanProject.Media;
using KanbanProject.Models;
using KanbanProject.ViewModels;
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace KanbanProject
{
	public partial class MainWindow : Window
	{
		private Point _dragStartPoint;
		private DropLineAdorner _dropLineAdorner;
		private bool _isDragging = false;

		public MainWindow()
		{
			InitializeComponent();
			PreviewKeyDown += OnMainKeyDown;
			Loaded += MainWindow_Loaded;
			Closing += MainWindow_Closing;
		}

		private void Column_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (DataContext is MainViewModel vm)
				vm.SelectedCard = (sender as ListBox)?.SelectedItem as BoardCard;
		}

		// 화면 정보 저장
		private void MainWindow_Loaded(object sender, RoutedEventArgs e)
		{
			if (DataContext is MainViewModel vm)
			{
				WindowState = WindowState.Normal;

				Width = vm.WindowWidth;
				Height = vm.WindowHeight;

				CenterWindowOnScreen();

				WindowState = vm.SavedWindowState;
			}
		}
		private void CenterWindowOnScreen()
		{
			var screenWidth = SystemParameters.PrimaryScreenWidth;
			var screenHeight = SystemParameters.PrimaryScreenHeight;

			Left = (screenWidth - this.Width) / 2;
			Top = (screenHeight - this.Height) / 2;
		}
		private void SaveWindowState()
		{
			if (DataContext is MainViewModel vm)
			{
				var bounds = WindowState == WindowState.Normal
					? new Rect(Left, Top, Width, Height)
					: RestoreBounds;

				vm.WindowWidth = Math.Min(bounds.Width, SystemParameters.PrimaryScreenWidth);
				vm.WindowHeight = Math.Min(bounds.Height,SystemParameters.PrimaryScreenHeight);
				vm.SavedWindowState = WindowState;
			}
		}
		private void MainWindow_Closing(object sender, CancelEventArgs e)
		{
			SaveWindowState();
		}

		// esc키
		private void OnMainKeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Escape)
			{
				var result = MessageBox.Show(
					"정말 종료하시겠습니까?",
					"종료 확인",
					MessageBoxButton.YesNo,
					MessageBoxImage.Question);

				if (result == MessageBoxResult.Yes)
				{
					Close();
				}
				e.Handled = true;
			}
		}
		// 더블클릭
		private void Card_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			if (sender is FrameworkElement fe && fe.DataContext is BoardCard card)
			{
				(DataContext as MainViewModel)?.OpenEditCommand.Execute(card);
			}
		}
		// 드래그
		private void Card_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			var fe = sender as FrameworkElement;
			if (fe == null) return;

			_dragStartPoint = e.GetPosition(null);
			_isDragging = false;
			try { Mouse.Capture(fe); } catch { }
		}
		private void Card_MouseMove(object sender, MouseEventArgs e)
		{
			if (e.LeftButton != MouseButtonState.Pressed)
				return;

			Point current = e.GetPosition(null);

			if (!_isDragging &&
				(Math.Abs(current.X - _dragStartPoint.X) > SystemParameters.MinimumHorizontalDragDistance ||
				 Math.Abs(current.Y - _dragStartPoint.Y) > SystemParameters.MinimumVerticalDragDistance))
			{
				_isDragging = true;

				var fe = sender as FrameworkElement;
				var card = fe?.DataContext as BoardCard;
				if (card != null)
				{
					try { DragDrop.DoDragDrop(fe, card, DragDropEffects.Move); }
					catch { }
					finally
					{
						if (Mouse.Captured == fe)
							Mouse.Capture(null);
						_isDragging = false;
					}
				}
			}
		}
		private void Column_PreviewDragOver(object sender, DragEventArgs e)
		{
			if (!e.Data.GetDataPresent(typeof(BoardCard))) return;

			var listBox = sender as ListBox;
			if (listBox == null) return;

			e.Effects = DragDropEffects.Move;
			e.Handled = true;

			var point = e.GetPosition(listBox);
			var targetItem = GetItemAt(listBox, point);

			double yOffset;
			if (targetItem != null)
			{
				var container = listBox.ItemContainerGenerator.ContainerFromItem(targetItem) as FrameworkElement;
				if (container != null)
				{
					var itemTop = container.TranslatePoint(new Point(0, 0), listBox).Y;
					var itemHeight = container.ActualHeight;
					yOffset = (point.Y < itemTop + itemHeight / 2) ? itemTop : itemTop + itemHeight;
				}
				else
				{
					yOffset = point.Y;
				}
			}
			else
			{
				yOffset = listBox.ActualHeight;
			}

			var adornerLayer = AdornerLayer.GetAdornerLayer(listBox);
			if (_dropLineAdorner == null)
			{
				_dropLineAdorner = new DropLineAdorner(listBox, yOffset);
				adornerLayer.Add(_dropLineAdorner);
			}
			else
			{
				_dropLineAdorner.Update(yOffset);
			}
		}
		private void Column_DragLeave(object sender, DragEventArgs e)
		{
			if (_dropLineAdorner != null)
			{
				var adornerLayer = AdornerLayer.GetAdornerLayer(_dropLineAdorner.AdornedElement);
				adornerLayer.Remove(_dropLineAdorner);
				_dropLineAdorner = null;
			}
		}
		private void ListBox_Drop(object sender, DragEventArgs e)
		{
			if (!e.Data.GetDataPresent(typeof(BoardCard))) return;

			var droppedCard = e.Data.GetData(typeof(BoardCard)) as BoardCard;
			if (droppedCard == null) return;

			var listBox = sender as ListBox;
			if (listBox == null) return;

			var vm = DataContext as MainViewModel;
			if (vm == null) return;

			string targetTag = listBox.Tag?.ToString();
			var point = e.GetPosition(listBox);
			var targetItem = GetItemAt(listBox, point);

			if (_dropLineAdorner != null)
			{
				var adornerLayer = AdornerLayer.GetAdornerLayer(_dropLineAdorner.AdornedElement);
				adornerLayer.Remove(_dropLineAdorner);
				_dropLineAdorner = null;
			}

			if (targetItem == droppedCard)
				return;

			CardStatus targetStatus = CardStatus.ToDo;
			switch (targetTag)
			{
				case "ToDo": targetStatus = CardStatus.ToDo; break;
				case "InProgress": targetStatus = CardStatus.InProgress; break;
				case "Done": targetStatus = CardStatus.Done; break;
			}

			var targetList = listBox.ItemsSource as System.Collections.IList;
			int insertIndex = targetList?.Count ?? 0;

			if (targetItem != null && targetList != null)
			{
				var container = listBox.ItemContainerGenerator.ContainerFromItem(targetItem) as FrameworkElement;
				if (container != null)
				{
					var itemTop = container.TranslatePoint(new Point(0, 0), listBox).Y;
					var itemHeight = container.ActualHeight;

					if (point.Y < itemTop + itemHeight / 2)
						insertIndex = targetList.IndexOf(targetItem);
					else
						insertIndex = targetList.IndexOf(targetItem) + 1;
				}
			}

			vm.MoveCard(droppedCard.Id, targetStatus, insertIndex);
			vm.SelectedSortOption = "사용자 정의";
		}
		private BoardCard GetItemAt(ListBox listBox, Point point)
		{
			var element = listBox.InputHitTest(point) as DependencyObject;
			while (element != null && element != listBox)
			{
				if (element is ListBoxItem item)
					return item.DataContext as BoardCard;
				element = VisualTreeHelper.GetParent(element);
			}
			return null;
		}
	}
}
