using System;
using KanbanShared.Enums;

namespace KanbanShared.DTOs
{
    public class CreateCardRequestDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public string Assignee { get; set; }

        public CardStatus Status { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? DueDate { get; set; }

        public string TagsText { get; set; }

        public string AuthorUserId { get; set; }

        public string AuthorName { get; set; }

        public UserRank AuthorRank { get; set; }
    }
}

