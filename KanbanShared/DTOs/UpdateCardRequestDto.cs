using System;
using KanbanShared.Enums;

namespace KanbanShared.DTOs
{
    public class UpdateCardRequestDto
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Assignee { get; set; }

        public CardStatus Status { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? DueDate { get; set; }

        public string TagsText { get; set; }

        public string RequestUserId { get; set; } //요청자 ID

        public UserRank RequestUserRank { get; set; } //요청자 직급

        public bool RequestIsAdmin { get; set; } //관리자 여부
    }
}
