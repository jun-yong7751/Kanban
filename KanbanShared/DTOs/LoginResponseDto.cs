using KanbanShared.Enums;

namespace KanbanShared.DTOs
{
    public class LoginResponseDto : BasicResponseDto
    {
        public string UserId { get; set; }

        public string Name { get; set; }

        public UserRank Rank { get; set; }

        public bool IsAdmin { get; set; }
    }
}