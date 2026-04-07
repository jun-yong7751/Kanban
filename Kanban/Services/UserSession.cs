using KanbanShared.Enums;

namespace Kanban.Services
{
    public class UserSession
    {
        public static string UserId {  get; set; }

        public static string Name { get; set; }

        public static UserRank Rank {  get; set; }

        public static bool IsAdmin { get; set; }

        public static bool IsLoggedIn
        {
            get {return string.IsNullOrWhiteSpace(UserId)==false;}
        }

        public static void Clear()
        {
            UserId = null;
            Name = null;
            Rank = UserRank.Researcher;
            IsAdmin = false;
        }
    }
}
