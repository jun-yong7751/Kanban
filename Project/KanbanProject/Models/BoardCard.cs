using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text.Json.Serialization;

namespace KanbanProject.Models
{
	public enum CardStatus
	{
		ToDo,
		InProgress,
		Done
	}
	public enum DeadlineLevel
	{
		Safe,
		Near,
		Soon,
		Today,
		Overdue
	}
	public class BoardCard : INotifyPropertyChanged
	{
		public bool IsArchived { get; set; } = false;
		public int Id { get; set; }
		public string Assignee { get; set; }
		public CardStatus Status { get; set; }
		public string Title { get; set; }
		
		private ObservableCollection<string> _tags;
		public ObservableCollection<string> Tags
		{
			get => _tags ?? (_tags = new ObservableCollection<string>());
			set
			{
				_tags = value ?? new ObservableCollection<string>();
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Tags)));
			}
		}

		private DateTime _deadline = DateTime.Now;
		public DateTime Deadline
		{
			get => _deadline;
			set
			{
				_deadline = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Deadline)));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DeadlineLevel)));
			}
		}
		public DateTime? CompletedDate { get; set; }
		public string Content { get; set; }
		public int Order { get; set; } = 0;

		// 저장 안함
		[JsonIgnore]
		public DeadlineLevel DeadlineLevel
		{
			get
			{
				int days = (Deadline - DateTime.Now).Days;
				if (days < 0) return DeadlineLevel.Overdue;
				if (days == 0) return DeadlineLevel.Today;
				if (days <= 2) return DeadlineLevel.Soon;
				if (days <= 5) return DeadlineLevel.Near;
				return DeadlineLevel.Safe;
			}
		}

		public BoardCard Clone()
		{
			return new BoardCard
			{
				IsArchived = this.IsArchived,
				Id = this.Id,
				Assignee = this.Assignee,
				Status = this.Status,
				Title = this.Title,
				Content = this.Content,
				Deadline = this.Deadline,
				CompletedDate = this.CompletedDate,
				Order = this.Order,

				Tags = new ObservableCollection<string>(
					this.Tags != null ? this.Tags.ToList() : new List<string>()
				)
			};
		}
		public void CopyProperties(BoardCard other)
		{
			Title = other.Title;
			Content = other.Content;
			Status = other.Status;
			Deadline = other.Deadline;
			IsArchived = other.IsArchived;
			Assignee = other.Assignee;
			CompletedDate = other.CompletedDate;
			Order = other.Order;
			Tags = new ObservableCollection<string>(other.Tags);
		}

		public event PropertyChangedEventHandler PropertyChanged;
	}
}
