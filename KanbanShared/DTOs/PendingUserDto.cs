using KanbanShared.Enums;

namespace KanbanShared.DTOs
{
    public class PendingUserDto
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        public string Name { get; set; }

        public UserRank Rank { get; set; }

        public bool IsApproved { get; set; }

        public bool IsAdmin { get; set; }
    }
}
