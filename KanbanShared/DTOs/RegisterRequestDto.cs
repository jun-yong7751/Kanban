using KanbanShared.Enums;

namespace KanbanShared.DTOs
{
    public class RegisterRequestDto
    {
        public string Id { get; set; }

        public string Password { get; set; }

        public string Name { get; set; }

        public UserRank Rank { get; set; }
    }
}