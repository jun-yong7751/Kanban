using System;
using KanbanShared.Enums;

namespace KanbanServer.Models
{
    public class CardModel
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Assignee { get; set; }

        public CardStatus Status { get; set; }

        public DateTime? StartDate {  get; set; }

        public DateTime? DueDate { get; set; }

        public string TagsText { get; set; }

        public string AuthorUserId { get; set; }

        public string AuthorName { get; set; }

        public UserRank AuthorRank { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? DeletedAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
