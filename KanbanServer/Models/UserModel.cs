using System;
using KanbanServer.Models;

using KanbanShared.Enums;

namespace KanbanServer.Models
{
    public class UserModel
    {
        public int Id {  get; set; }

        public string UserId {  get; set; }

        public string Password {  get; set; }

        public string Name { get; set; }

        public UserRank Rank { get; set; }

        public bool IsApproved {  get; set; }

        public bool IsAdmin {  get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt {  get; set; }
    }
}
