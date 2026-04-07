using Kanban.Commands;
using Kanban.Models;
using Kanban.Services;
using KanbanShared.DTOs;
using KanbanShared.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Kanban.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public ICommand AddCardCommand { get; }
        public ICommand EditCardCommand { get; }
        public ICommand DeleteCardCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand ShowLogsCommand { get; }
        public ICommand ShowDeletedCardsCommand { get; }
        public ICommand ShowPendingUsersCommand { get; }
        public ICommand ViewCardCommand { get; }

        public ObservableCollection<CardModel> TodoCards { get; } = new ObservableCollection<CardModel>();
        public ObservableCollection<CardModel> DoingCards { get; } = new ObservableCollection<CardModel>();
        public ObservableCollection<CardModel> DoneCards { get; } = new ObservableCollection<CardModel>();
        public ObservableCollection<string> SortOptions { get; } = new ObservableCollection<string>
        {
            "최신순",
            "오래된순",
            "마감일순",
            "가,나,다순"
        };

        private readonly CardServerService cardServerService;
        private readonly DialogService dialogService;

        private ObservableCollection<CardModel> allCards = new ObservableCollection<CardModel>();
        public ObservableCollection<CardModel> AllCards
        {
            get { return allCards; }
            set
            {
                if (allCards == value)
                    return;

                allCards = value;
                OnPropertyChanged();
            }
        }

        private string selectedSortOption = "최신순";
        public string SelectedSortOption
        {
            get { return selectedSortOption; }
            set
            {
                if (selectedSortOption == value)
                    return;

                selectedSortOption = value;
                OnPropertyChanged();
                ApplyView();
            }
        }

        private DateTime? startDate;
        public DateTime? StartDate
        {
            get { return startDate; }
            set
            {
                if (startDate == value)
                    return;

                startDate = value;
                OnPropertyChanged();
                ApplyView();
            }
        }

        private DateTime? endDate;
        public DateTime? EndDate
        {
            get { return endDate; }
            set
            {
                if (endDate == value)
                    return;

                endDate = value;
                OnPropertyChanged();
                ApplyView();
            }
        }

        private string tagKeyword;
        public string TagKeyword
        {
            get { return tagKeyword; }
            set
            {
                if (tagKeyword == value)
                    return;

                tagKeyword = value;
                OnPropertyChanged();
                ApplyView();
            }
        }

        private string assigneeKeyword;
        public string AssigneeKeyword
        {
            get { return assigneeKeyword; }
            set
            {
                if (assigneeKeyword == value)
                    return;

                assigneeKeyword = value;
                OnPropertyChanged();
                ApplyView();
            }
        }

        private CardModel selectedTodoCard;
        public CardModel SelectedTodoCard
        {
            get { return selectedTodoCard; }
            set
            {
                if (selectedTodoCard == value)
                    return;

                selectedTodoCard = value;

                if (value != null)
                {
                    SelectedDoingCard = null;
                    SelectedDoneCard = null;
                }

                OnPropertyChanged();
            }
        }

        private CardModel selectedDoingCard;
        public CardModel SelectedDoingCard
        {
            get { return selectedDoingCard; }
            set
            {
                if (selectedDoingCard == value)
                    return;

                selectedDoingCard = value;

                if (value != null)
                {
                    SelectedTodoCard = null;
                    SelectedDoneCard = null;
                }

                OnPropertyChanged();
            }
        }

        private CardModel selectedDoneCard;
        public CardModel SelectedDoneCard
        {
            get { return selectedDoneCard; }
            set
            {
                if (selectedDoneCard == value)
                    return;

                selectedDoneCard = value;

                if (value != null)
                {
                    SelectedTodoCard = null;
                    SelectedDoingCard = null;
                }

                OnPropertyChanged();
            }
        }

        public bool IsAdminUser
        {
            get { return UserSession.IsAdmin; }
        }

        public MainViewModel()
        {
            cardServerService = new CardServerService();
            dialogService = new DialogService();

            AddCardCommand = new RelayCommand(AddCardExecute, AddCardCanExecute);
            EditCardCommand = new RelayCommand(EditCardExecute, EditCardCanExecute);
            DeleteCardCommand = new RelayCommand(DeleteCardExecute, DeleteCardCanExecute);
            RefreshCommand = new RelayCommand(RefreshExecute, RefreshCanExecute);
            ShowLogsCommand = new RelayCommand(ShowLogsExecute, ShowLogsCanExecute);
            ShowDeletedCardsCommand = new RelayCommand(ShowDeletedCardsExecute, ShowDeletedCardsCanExecute);
            ShowPendingUsersCommand = new RelayCommand(ShowPendingUsersExecute, ShowPendingUsersCanExecute);
            ViewCardCommand = new RelayCommand(ViewCardExecute, ViewCardCanExecute);

            LoadCardsFromServer();

            OnPropertyChanged(nameof(IsAdminUser));
        }

        private void AddCardExecute(object parameter)
        {
            BoardEditViewModel viewModel = new BoardEditViewModel();
            viewModel.Assignee = UserSession.Name;

            bool? ok = dialogService.ShowBoardEditDialog(viewModel);

            if (ok != true)
                return;

            CardModel card = viewModel.Result;

            if (card == null)
                return;

            CreateCardRequestDto requestDto = new CreateCardRequestDto();
            requestDto.Title = card.Title;
            requestDto.Description = card.Description;
            requestDto.Assignee = card.Assignee;
            requestDto.Status = (CardStatus)((int)card.Status);
            requestDto.StartDate = card.StartDate;
            requestDto.DueDate = card.DueDate;
            requestDto.TagsText = card.TagsText;
            requestDto.AuthorUserId = UserSession.UserId;
            requestDto.AuthorName = UserSession.Name;
            requestDto.AuthorRank = UserSession.Rank;

            CreateCardResponseDto responseDto = cardServerService.CreateCard(requestDto);

            if (responseDto.Success == false)
            {
                MessageBox.Show(responseDto.Message);
                return;
            }

            LoadCardsFromServer();
        }

        private bool AddCardCanExecute(object parameter)
        {
            return true;
        }

        private void EditCardExecute(object parameter)
        {
            EditCard(parameter as CardModel);
        }

        private void EditCard(CardModel card)
        {
            if (card == null)
                return;

            if (CanManageCard(card) == false)
            {
                MessageBox.Show("이 카드는 수정할 권한이 없습니다.");
                return;
            }

            BoardEditViewModel viewModel = new BoardEditViewModel();
            viewModel.LoadFrom(card);
            viewModel.Assignee = UserSession.Name;

            bool? ok = dialogService.ShowBoardEditDialog(viewModel);

            if (ok != true)
                return;

            viewModel.ApplyTo(card);

            UpdateCardRequestDto requestDto = new UpdateCardRequestDto();
            requestDto.Id = card.Id;
            requestDto.Title = card.Title;
            requestDto.Description = card.Description;
            requestDto.Assignee = card.Assignee;
            requestDto.Status = (CardStatus)((int)card.Status);
            requestDto.StartDate = card.StartDate;
            requestDto.DueDate = card.DueDate;
            requestDto.TagsText = card.TagsText;
            requestDto.RequestUserId = UserSession.UserId;
            requestDto.RequestUserRank = UserSession.Rank;
            requestDto.RequestIsAdmin = UserSession.IsAdmin;

            UpdateCardResponseDto responseDto = cardServerService.UpdateCard(requestDto);

            if (responseDto.Success == false)
            {
                MessageBox.Show(responseDto.Message);
                return;
            }

            LoadCardsFromServer();
        }

        private bool EditCardCanExecute(object parameter)
        {
            CardModel card = parameter as CardModel;

            if (card == null)
                return false;

            return CanManageCard(card);
        }

        private void DeleteCardExecute(object parameter)
        {
            DeleteCard(parameter as CardModel);
        }

        private void DeleteCard(CardModel card)
        {
            if (card == null)
                return;

            if (CanManageCard(card) == false)
            {
                MessageBox.Show("이 카드는 삭제할 권한이 없습니다.");
                return;
            }

            DeleteCardRequestDto requestDto = new DeleteCardRequestDto();
            requestDto.Id = card.Id;
            requestDto.RequestUserId = UserSession.UserId;
            requestDto.RequestUserRank = UserSession.Rank;
            requestDto.RequestIsAdmin = UserSession.IsAdmin;

            DeleteCardResponseDto responseDto = cardServerService.DeleteCard(requestDto);

            if (responseDto.Success == false)
            {
                MessageBox.Show(responseDto.Message);
                return;
            }

            LoadCardsFromServer();
        }

        private bool DeleteCardCanExecute(object parameter)
        {
            CardModel card = parameter as CardModel;

            if (card == null)
                return false;

            return CanManageCard(card);
        }

        private void RefreshExecute(object parameter)
        {
            Refresh();
        }

        private bool RefreshCanExecute(object parameter)
        {
            return true;
        }

        private void Refresh()
        {
            StartDate = null;
            EndDate = null;
            TagKeyword = string.Empty;
            AssigneeKeyword = string.Empty;
            SelectedSortOption = "최신순";

            LoadCardsFromServer();
        }

        private void ShowLogsExecute(object parameter)
        {
            dialogService.ShowLogsWindow();
        }

        private bool ShowLogsCanExecute(object parameter)
        {
            return true;
        }

        private void ShowDeletedCardsExecute(object parameter)
        {
            dialogService.ShowDeletedCardsWindow();
        }

        private bool ShowDeletedCardsCanExecute(object parameter)
        {
            return true;
        }

        private void ShowPendingUsersExecute(object parameter)
        {
            dialogService.ShowPendingUsersWindow();
        }

        private bool ShowPendingUsersCanExecute(object parameter)
        {
            return true;
        }

        private void ViewCardExecute(object parameter)
        {
            CardModel card = parameter as CardModel;

            if (card == null)
                return;

            dialogService.ShowBoardViewDialog(card);
        }

        private bool ViewCardCanExecute(object parameter)
        {
            CardModel card = parameter as CardModel;

            if (card == null)
                return false;

            return true;
        }

        private bool CanManageCard(CardModel card)
        {
            if (card == null)
                return false;

            return PermissionService.CanEditCard(UserSession.IsAdmin, UserSession.Rank, card.AuthorRank);
        }

        private void LoadCardsFromServer()
        {
            GetCardsResponseDto responseDto = cardServerService.GetCards();

            if (responseDto == null)
            {
                MessageBox.Show("서버 응답이 없습니다.");
                return;
            }

            if (responseDto.Success == false)
            {
                MessageBox.Show(responseDto.Message);
                return;
            }

            ObservableCollection<CardModel> cards = new ObservableCollection<CardModel>();

            if (responseDto.Cards != null)
            {
                foreach (CardDto cardDto in responseDto.Cards)
                {
                    CardModel card = new CardModel();
                    card.Id = cardDto.Id;
                    card.Title = cardDto.Title;
                    card.Description = cardDto.Description;
                    card.Assignee = cardDto.Assignee;
                    card.Status = (CardModel.CardStatus)((int)cardDto.Status);
                    card.StartDate = cardDto.StartDate;
                    card.DueDate = cardDto.DueDate;
                    card.TagsText = cardDto.TagsText;
                    card.AuthorUserId = cardDto.AuthorUserId;
                    card.AuthorName = cardDto.AuthorName;
                    card.AuthorRank = cardDto.AuthorRank;

                    cards.Add(card);
                }
            }

            AllCards = cards;
            ApplyView();

            CommandManager.InvalidateRequerySuggested();
        }

        private void ApplyView()
        {
            TodoCards.Clear();
            DoingCards.Clear();
            DoneCards.Clear();

            IEnumerable<CardModel> cards = AllCards;

            cards = ApplySort(cards);
            cards = ApplyDateFilter(cards);
            cards = ApplyTagFilter(cards);
            cards = ApplyAssigneeFilter(cards);

            foreach (CardModel card in cards)
            {
                AddToStatus(card);
            }
        }

        private void AddToStatus(CardModel card)
        {
            switch (card.Status)
            {
                case CardModel.CardStatus.Todo:
                    TodoCards.Add(card);
                    break;

                case CardModel.CardStatus.Doing:
                    DoingCards.Add(card);
                    break;

                case CardModel.CardStatus.Done:
                    DoneCards.Add(card);
                    break;
            }
        }

        private IEnumerable<CardModel> ApplySort(IEnumerable<CardModel> cards)
        {
            switch (SelectedSortOption)
            {
                case "오래된순":
                    return cards.OrderBy(card => card.Id);

                case "가,나,다순":
                    return cards.OrderBy(card => card.Title);

                case "마감일순":
                    return cards
                        .OrderBy(card =>
                        {
                            if (card.DueDate != null)
                                return card.DueDate.Value;

                            return DateTime.MaxValue;
                        })
                        .ThenByDescending(card => card.Id);

                case "최신순":
                default:
                    return cards.OrderByDescending(card => card.Id);
            }
        }

        private IEnumerable<CardModel> ApplyDateFilter(IEnumerable<CardModel> cards)
        {
            if (StartDate == null && EndDate == null)
                return cards;

            DateTime? filterStart = null;
            if (StartDate != null)
                filterStart = StartDate.Value.Date;

            DateTime? filterEnd = null;
            if (EndDate != null)
                filterEnd = EndDate.Value.Date;

            DateTime? filterEndExclusive = null;
            if (filterEnd != null)
                filterEndExclusive = filterEnd.Value.AddDays(1);

            List<CardModel> result = new List<CardModel>();

            foreach (CardModel card in cards)
            {
                DateTime? cardStart = null;
                if (card.StartDate != null)
                    cardStart = card.StartDate.Value.Date;

                DateTime? cardEnd = null;
                if (card.DueDate != null)
                    cardEnd = card.DueDate.Value.Date;

                if (cardStart == null && cardEnd == null)
                    continue;

                if (cardStart == null)
                    cardStart = cardEnd;

                if (cardEnd == null)
                    cardEnd = cardStart;

                DateTime cardStartValue = cardStart.Value;
                DateTime cardEndExclusiveValue = cardEnd.Value.AddDays(1);

                bool include = true;

                if (filterStart != null)
                {
                    if (cardEndExclusiveValue <= filterStart.Value)
                        include = false;
                }

                if (filterEndExclusive != null)
                {
                    if (cardStartValue >= filterEndExclusive.Value)
                        include = false;
                }

                if (include == true)
                    result.Add(card);
            }

            return result;
        }

        private IEnumerable<CardModel> ApplyTagFilter(IEnumerable<CardModel> cards)
        {
            if (string.IsNullOrWhiteSpace(TagKeyword))
                return cards;

            string keyword = TagKeyword.Trim().ToLower();
            List<CardModel> result = new List<CardModel>();

            foreach (CardModel card in cards)
            {
                if (string.IsNullOrWhiteSpace(card.TagsText))
                    continue;

                string[] parts = card.TagsText.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                bool matched = false;

                foreach (string part in parts)
                {
                    string tag = part.Trim().ToLower();

                    if (tag == keyword)
                        matched = true;
                }

                if (matched == true)
                    result.Add(card);
            }

            return result;
        }

        private IEnumerable<CardModel> ApplyAssigneeFilter(IEnumerable<CardModel> cards)
        {
            if (string.IsNullOrWhiteSpace(AssigneeKeyword))
                return cards;

            string keyword = AssigneeKeyword.Trim().ToLower();
            List<CardModel> result = new List<CardModel>();

            foreach (CardModel card in cards)
            {
                if (string.IsNullOrWhiteSpace(card.Assignee))
                    continue;

                string assignee = card.Assignee.Trim().ToLower();

                if (assignee == keyword)
                    result.Add(card);
            }

            return result;
        }
    }
}