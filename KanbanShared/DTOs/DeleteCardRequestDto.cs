using KanbanShared.Enums;

namespace KanbanShared.DTOs
{
    public class DeleteCardRequestDto
    {
        public int Id { get; set; }

        public string RequestUserId { get; set; }

        public UserRank RequestUserRank { get; set; }

        public bool RequestIsAdmin { get; set; }
    }
}