using KanbanProject.Commands;
using KanbanProject.Models;
using KanbanProject.Services;
using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace KanbanProject.ViewModels
{
	public class ArchiveViewModel : IDisposable
	{
		private readonly MainViewModel _mainVm;
		private readonly IDialogService _dialogService;
		public ObservableCollection<BoardCard> ArchivedCards { get; }

		public ArchiveViewModel(MainViewModel mainVm, IDialogService dialogService)
		{
			_mainVm = mainVm;
			_dialogService = dialogService;

			ArchivedCards = new ObservableCollection<BoardCard>(_mainVm.Cards.Where(c => c.IsArchived));

			_mainVm.Cards.CollectionChanged += Cards_CollectionChanged;
			foreach (var c in _mainVm.Cards)
				c.PropertyChanged += Card_PropertyChanged;

			RestoreCommand = new RelayCommand(card => RestoreCard(card as BoardCard));
			DeleteCommand = new RelayCommand(card => DeleteCard(card as BoardCard));
		}
		private void Cards_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			if (e.NewItems != null)
			{
				foreach (BoardCard nc in e.NewItems)
				{
					if (nc.IsArchived && !ArchivedCards.Contains(nc))
						ArchivedCards.Add(nc);
					nc.PropertyChanged += Card_PropertyChanged;
				}
			}
			if (e.OldItems != null)
			{
				foreach (BoardCard oc in e.OldItems)
				{
					if (ArchivedCards.Contains(oc))
						ArchivedCards.Remove(oc);
					oc.PropertyChanged -= Card_PropertyChanged;
				}
			}
		}
		private void Card_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(BoardCard.IsArchived))
			{
				var card = (BoardCard)sender;
				if (card.IsArchived)
				{
					if (!ArchivedCards.Contains(card)) ArchivedCards.Add(card);
				}
				else
				{
					if (ArchivedCards.Contains(card)) ArchivedCards.Remove(card);
				}
			}
		}
		private void ArchiveWindow_Closed(object sender, EventArgs e)
		{
			if (_mainVm is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}

		// 커맨드 프로퍼티
		public ICommand RestoreCommand { get; }
		public ICommand DeleteCommand { get; }

		// 버튼
		private void RestoreCard(BoardCard card)
		{
			_mainVm.RestoreArchivedCard(card);
			ArchivedCards.Remove(card);
			_dialogService.ShowMessage("복원되었습니다.", "완료");
		}
		private void DeleteCard(BoardCard card)
		{
			if (_mainVm.DeleteCard(card))
				ArchivedCards.Remove(card);
		}

		// 청소
		public void Dispose()
		{
			_mainVm.Cards.CollectionChanged -= Cards_CollectionChanged;

			foreach (var c in _mainVm.Cards)
			{
				c.PropertyChanged -= Card_PropertyChanged;
			}
		}
	}
}
