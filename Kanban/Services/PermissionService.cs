using KanbanShared.Enums;

namespace Kanban.Services
{
    public class PermissionService
    {
        public static bool CanEditCard(bool isAdmin, UserRank loginUserRank, UserRank targetAuthorRank)
        {
            if (isAdmin == true)
                return true;

            if ((int)loginUserRank >= (int)targetAuthorRank)
                return true;

            return false;
        }
    }
}