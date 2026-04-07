using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using KanbanProject.Models;
using KanbanProject.Commands;

namespace KanbanProject.ViewModels
{
	public class ArchiveWindowViewModel
	{
		private readonly MainViewModel _mainVm;
		public ObservableCollection<BoardCard> ArchivedCards { get; }

		// 커맨드
		public ICommand RestoreCommand { get; }
		public ICommand DeleteCommand { get; }

		// 생성자
		public ArchiveWindowViewModel(MainViewModel mainVm)
		{
			_mainVm = mainVm;
			ArchivedCards = new ObservableCollection<BoardCard>(
				_mainVm.Cards.Where(c => c.isArchived)
			);

			RestoreCommand = new RelayCommand(card => RestoreCard(card as BoardCard));
			DeleteCommand = new RelayCommand(card => DeleteCard(card as BoardCard));
		}

		// 버튼
		private void RestoreCard(BoardCard card)
		{
			if (card == null) return;

			card.isArchived = false;
			card.completedDate = null;
			ArchivedCards.Remove(card);

			_mainVm.SaveCards();
			_mainVm.ApplyAll();
			_mainVm.RefreshColumns();

			MessageBox.Show($"'{card.title}' 카드가 복원되었습니다.", "복원 완료",
				MessageBoxButton.OK, MessageBoxImage.Information);
		}
		private void DeleteCard(BoardCard card)
		{
			if (card == null) return;

			var result = MessageBox.Show(
				$"'{card.title}' 카드를 영구 삭제하시겠습니까?",
				"삭제 확인",
				MessageBoxButton.YesNo,
				MessageBoxImage.Warning
			);

			if (result == MessageBoxResult.Yes)
			{
				_mainVm.Cards.Remove(card);
				ArchivedCards.Remove(card);

				_mainVm.SaveCards();
				_mainVm.RefreshColumns();
			}
		}
	}
}
