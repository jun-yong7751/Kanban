using KanbanProject.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace KanbanProject.Services
{
	public class CardService : ICardService
	{
		private ObservableCollection<BoardCard> _cards;

		public CardService()
		{
		}
		private int GetNextOrder(CardStatus status, int? excludeId = null)
		{
			if (_cards == null) throw new InvalidOperationException("CardService가 초기화되지 않았습니다.");

			return _cards
				.Where(c => !c.IsArchived && c.Status == status && c.Id != excludeId)
				.Select(c => c.Order)
				.DefaultIfEmpty(-1)
				.Max() + 1;
		}
		public BoardCard Create(BoardCard card)
		{
			if (_cards == null) throw new InvalidOperationException("CardService가 초기화되지 않았습니다.");
			int nextId = (_cards.Any()) ? _cards.Max(c => c.Id) + 1 : 1;
			card.Id = nextId;
			card.Order = GetNextOrder(card.Status);
			if (card.Status == CardStatus.Done && !card.CompletedDate.HasValue)
				card.CompletedDate = DateTime.Now;
			_cards.Add(card);
			return card;
		}
		public void Update(BoardCard edited, int? insertIndex = null)
		{
			if (_cards == null) throw new InvalidOperationException("CardService가 초기화되지 않았습니다.");
			BoardCard existing = null;
			foreach (var c in _cards)
			{
				if (c.Id == edited.Id)
				{
					existing = c;
					break;
				}
			}
			if (existing == null) return;

			bool statusChanged = existing.Status != edited.Status;

			existing.CopyProperties(edited);

			if (statusChanged || insertIndex.HasValue)
			{
				if (insertIndex.HasValue)
				{
					var list = _cards
						.Where(c => !c.IsArchived && c.Status == edited.Status && c.Id != edited.Id)
						.OrderBy(c => c.Order)
						.ToList();

					int idx = insertIndex.Value;
					if (idx < 0) idx = 0;
					if (idx > list.Count) idx = list.Count;

					list.Insert(idx, existing);

					for (int i = 0; i < list.Count; i++)
						list[i].Order = i;
				}
				else
				{
					existing.Order = GetNextOrder(edited.Status, edited.Id);
				}

				if (edited.Status == CardStatus.Done)
					existing.CompletedDate = DateTime.Now;
				else
					existing.CompletedDate = null;
			}
		}
		public void Delete(BoardCard card)
		{
			if (_cards == null) throw new InvalidOperationException("CardService가 초기화되지 않았습니다.");
			_cards.Remove(card);
		}
		public void Archive(BoardCard card)
		{
			card.IsArchived = true;
			if (!card.CompletedDate.HasValue)
				card.CompletedDate = System.DateTime.Now;
		}
		public void Restore(BoardCard card)
		{
			card.IsArchived = false;
		}
		public void AutoArchiveDoneCards(TimeSpan olderThan)
		{
			if (_cards == null) throw new InvalidOperationException("CardService가 초기화되지 않았습니다.");

			int days = (int)olderThan.TotalDays;
			DateTime thresholdDate = DateTime.Today.AddDays(-days);

			foreach (var card in _cards)
			{
				if (card.IsArchived)
					continue;

				if (card.Status == CardStatus.Done &&
					card.CompletedDate.HasValue &&
					card.CompletedDate.Value.Date <= thresholdDate)
				{
					Archive(card);
				}
			}
		}
		public void Initialize(ObservableCollection<BoardCard> cards)
		{
			if (_cards != null) throw new InvalidOperationException("CardService는 이미 초기화되었습니다.");
			_cards = cards;
		}
	}
}
