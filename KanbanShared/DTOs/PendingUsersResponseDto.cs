using System.Collections.Generic;

namespace KanbanShared.DTOs
{
    public class PendingUsersResponseDto
    {
        public bool Success { get; set; }

        public string Message { get; set; }

        public List<PendingUserDto> Users { get; set; }
    }
}