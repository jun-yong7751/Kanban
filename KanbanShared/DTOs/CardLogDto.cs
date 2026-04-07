using System;

namespace KanbanShared.DTOs
{
    public class CardLogDto
    {
        public int Id { get; set; }

        public int? CardId { get; set; }

        public string Title { get; set; }

        public string Action { get; set; }

        public int? FromStatus { get; set; }

        public int? ToStatus { get; set; }

        public string Message { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}