using Kanban.Models;
using Kanban.Services;
using KanbanShared.DTOs;
using System.Collections.ObjectModel;
using System.Windows;

namespace Kanban.ViewModels
{
    public class DeletedCardsViewModel : BaseViewModel
    {
        public ObservableCollection<CardModel> DeletedCards { get; } = new ObservableCollection<CardModel>();

        private readonly CardServerService cardServerService;

        public DeletedCardsViewModel()
        {
            cardServerService = new CardServerService();

            LoadDeletedCards();
        }

        private void LoadDeletedCards()
        {
            GetDeletedCardsResponseDto responseDto = cardServerService.GetDeletedCards();

            if (responseDto == null)
            {
                MessageBox.Show("삭제 이력 응답이 없습니다.");
                return;
            }

            if (responseDto.Success == false)
            {
                MessageBox.Show(responseDto.Message);
                return;
            }

            DeletedCards.Clear();

            if (responseDto.Cards == null)
                return;

            foreach (CardDto cardDto in responseDto.Cards)
            {
                CardModel card = new CardModel();
                card.Id = cardDto.Id;
                card.Title = cardDto.Title;
                card.Description = cardDto.Description;
                card.Assignee = cardDto.Assignee;
                card.Status = (CardModel.CardStatus)((int)cardDto.Status);
                card.StartDate = cardDto.StartDate;
                card.DueDate = cardDto.DueDate;
                card.TagsText = cardDto.TagsText;
                card.AuthorUserId = cardDto.AuthorUserId;
                card.AuthorName = cardDto.AuthorName;
                card.AuthorRank = cardDto.AuthorRank;

                DeletedCards.Add(card);
            }
        }
    }
}