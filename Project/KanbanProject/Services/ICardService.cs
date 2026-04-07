using KanbanProject.Models;
using System;
using System.Collections.ObjectModel;

namespace KanbanProject.Services
{
	public interface ICardService
	{
		BoardCard Create(BoardCard card);
		void Update(BoardCard edited, int? insertIndex = null);
		void Delete(BoardCard card);
		void Archive(BoardCard card);
		void Restore(BoardCard card);
		void AutoArchiveDoneCards(TimeSpan olderThan);
		void Initialize(ObservableCollection<BoardCard> cards);
	}
}
