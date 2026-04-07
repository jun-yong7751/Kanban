using KanbanProject.Models;
using KanbanProject.Commands;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using System.Linq;
using System.Collections.Generic;
using System.Windows;

namespace KanbanProject.ViewModels
{
	public class EditPopupViewModel : INotifyPropertyChanged
	{
		public event PropertyChangedEventHandler PropertyChanged;
		public event Action<bool> RequestClose;

		private BoardCard _editingCard;
		public BoardCard EditingCard
		{
			get => _editingCard;
			set
			{
				_editingCard = value;
				OnPropertyChanged(nameof(EditingCard));
			}
		}

		private string _newTagText;
		public string NewTagText
		{
			get => _newTagText;
			set
			{
				_newTagText = value;
				OnPropertyChanged(nameof(NewTagText));
			}
		}
		
		private ObservableCollection<string> _availableTags;
		public ObservableCollection<string> AvailableTags
		{
			get => _availableTags ?? (_availableTags = new ObservableCollection<string>());
			set
			{
				_availableTags = value ?? new ObservableCollection<string>();
				OnPropertyChanged(nameof(AvailableTags));
			}
		}

		// 커맨드
		public ICommand AddTagCommand { get; }
		public ICommand SaveCommand { get; }
		public ICommand CancelCommand { get; }
		public ICommand RemoveTagCommand { get; }

		// 생성자
		public EditPopupViewModel(BoardCard card = null, IEnumerable<string> availableTags = null)
		{
			EditingCard = card != null ? new BoardCard
			{
				id = card.id,
				title = card.title,
				pic = card.pic,
				tags = new ObservableCollection<string>(card.tags ?? new ObservableCollection<string>()),
				status = card.status,
				deadline = card.deadline,
				content = card.content
			}
				: new BoardCard();

			AvailableTags = new ObservableCollection<string>(
				(availableTags ?? Enumerable.Empty<string>())
					.Where(t =>
						!string.IsNullOrWhiteSpace(t) &&
						!t.Equals("All", StringComparison.OrdinalIgnoreCase) &&
						!t.Equals("None", StringComparison.OrdinalIgnoreCase))
					.Select(t => t.Trim())
					.Distinct(StringComparer.OrdinalIgnoreCase)
			);

			AddTagCommand = new RelayCommand(_ => AddTag());
			RemoveTagCommand = new RelayCommand(tag => RemoveTag(tag as string));
			SaveCommand = new RelayCommand(_ => Save());
			CancelCommand = new RelayCommand(_ => Cancel());
		}
		
		// 버튼
		private void AddTag()
		{
			if (!string.IsNullOrWhiteSpace(NewTagText))
			{
				var tag = NewTagText.Trim();

				if (tag.Equals("All", StringComparison.OrdinalIgnoreCase) ||
					tag.Equals("None", StringComparison.OrdinalIgnoreCase))
				{
					return;
				}

				if (!EditingCard.tags.Contains(tag))
					EditingCard.tags.Add(tag);

				if (!AvailableTags.Contains(tag))
					AvailableTags.Add(tag);

				NewTagText = "";
				OnPropertyChanged(nameof(NewTagText));
			}
		}
		private void RemoveTag(string tag)
		{
			if (string.IsNullOrWhiteSpace(tag))
				return;

			if (EditingCard.tags.Contains(tag))
				EditingCard.tags.Remove(tag);
		}
		private void Save()
		{
			var missingFields = new List<string>();

			if (string.IsNullOrWhiteSpace(EditingCard.title))
				missingFields.Add("제목");
			if (string.IsNullOrWhiteSpace(EditingCard.pic))
				missingFields.Add("담당자");

			if (missingFields.Count > 0)
			{
				string fields = string.Join(", ", missingFields);
				MessageBox.Show(
					$"다음 항목을 입력해주세요:\n{fields}",
					"필수 항목 누락",
					MessageBoxButton.OK,
					MessageBoxImage.Warning
				);
				return;
			}
			RequestClose?.Invoke(true);
		}
		private void Cancel() => RequestClose?.Invoke(false);

		// 라디오 버튼
		public bool IsToDo
		{
			get => EditingCard.status == CardStatus.ToDo;
			set { if (value) EditingCard.status = CardStatus.ToDo; }
		}
		public bool IsInProgress
		{
			get => EditingCard.status == CardStatus.InProgress;
			set { if (value) EditingCard.status = CardStatus.InProgress; }
		}
		public bool IsDone
		{
			get => EditingCard.status == CardStatus.Done;
			set { if (value) EditingCard.status = CardStatus.Done; }
		}

		private void OnPropertyChanged(string propertyName) =>
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
