using KanbanShared.Enums;

namespace KanbanShared.DTOs
{
    public class ApproveUserRequestDto
    {
        public int Id { get; set; }

        public UserRank Rank {  get; set; }

        public bool IsAdmin { get; set; }
    }
}
