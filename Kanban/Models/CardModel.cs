using System;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.Models
{
    public class CardModel
    {
        public int Id { get; set; }

        public string Title {  get; set; }

        public string Assignee {  get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? DueDate { get; set; }

        public string TagsText { get; set; }

        public string Description { get; set; }

        public CardStatus Status { get; set; }

        public string AuthorUserId { get; set; }

        public string AuthorName { get; set; }

        public KanbanShared.Enums.UserRank AuthorRank { get; set; }

        public enum CardStatus
        {
            Todo = 0,
            Doing = 1,
            Done =2
        }

        public string AuthorRankText
        {
            get
            {
                switch (AuthorRank)
                {
                    case KanbanShared.Enums.UserRank.Researcher:
                        return "연구원";

                    case KanbanShared.Enums.UserRank.Junior:
                        return "주임";

                    case KanbanShared.Enums.UserRank.Associate:
                        return "전임";

                    case KanbanShared.Enums.UserRank.Senior:
                        return "선임";

                    case KanbanShared.Enums.UserRank.Chief:
                        return "책임";

                    case KanbanShared.Enums.UserRank.Principal:
                        return "수석";

                    default:
                        return "";
                }
            }
        }

        public string AuthorDisplayText
        {
            get
            {
                return $"{AuthorName} {AuthorRankText}";
            }
        }
    }
}
