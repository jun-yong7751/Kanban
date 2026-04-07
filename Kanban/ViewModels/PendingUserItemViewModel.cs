using KanbanShared.Enums;
using System.Collections.ObjectModel;

namespace Kanban.ViewModels
{
    public class PendingUserItemViewModel : BaseViewModel
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        public string Name { get; set; }

        public bool IsAdmin { get; set; }

        public ObservableCollection<UserRank> RankOptions { get; } = new ObservableCollection<UserRank>
        {
            UserRank.Researcher,
            UserRank.Junior,
            UserRank.Associate,
            UserRank.Senior,
            UserRank.Chief,
            UserRank.Principal
        };

        private UserRank selectedRank;
        public UserRank SelectedRank
        {
            get { return selectedRank; }
            set
            {
                if (selectedRank == value)
                    return;
                selectedRank = value;
                OnPropertyChanged();
            }
        }
    }
}
