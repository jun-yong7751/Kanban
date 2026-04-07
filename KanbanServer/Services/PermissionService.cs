using KanbanShared.Enums;

namespace KanbanServer.Services
{
    public static class PermissionService //카드 수정 권한 판단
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