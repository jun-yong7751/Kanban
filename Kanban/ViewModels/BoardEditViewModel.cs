using System;
using System.Linq;
using System.Windows.Input;
using System.Collections.ObjectModel;
using Kanban.Commands;
using Kanban.Models;
using System.Runtime.CompilerServices;
using System.Reflection;

namespace Kanban.ViewModels
{
    public class BoardEditViewModel : BaseViewModel
    {
        public event Action<bool?> RequestClose;

        public ICommand AddTagCommand { get; }
        public ICommand RemoveTagCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public ObservableCollection<string> Tags { get; } = new ObservableCollection<string>();

        public CardModel Result {  get; set; }

        private string title;
        public string Title
        {
            get { return title; }
            set
            {
                title = value;
                OnPropertyChanged();
            }

        }

        private string assignee;
        public string Assignee
        {
            get { return assignee; }
            set
            {
                assignee = value;
                OnPropertyChanged();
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
            }
        }

        private DateTime? dueDate;
        public DateTime? DueDate
        {
            get { return dueDate; }
            set
            {
                dueDate = value;
                OnPropertyChanged();
            }
        }

        private string description;
        public string Description
        {
            get { return description; }
            set
            {
                description = value;
                OnPropertyChanged();
            }
        }

        private CardModel.CardStatus status = CardModel.CardStatus.Todo;
        public CardModel.CardStatus Status
        {
            get { return status; }
            set
            {
                status = value;
                OnPropertyChanged();
            }
        }

        private string taginput;
        public string TagInput
        {
            get => taginput;
            set
            {
                taginput = value;
                OnPropertyChanged();
            }
        }

        public BoardEditViewModel()
        {
            AddTagCommand = new RelayCommand(AddTagExecute, AddTagCanExecute);

            RemoveTagCommand = new RelayCommand(RemoveTagExecute, RemoveTagCanExecute);

            SaveCommand = new RelayCommand(SaveExecute, SaveCanExecute);

            CancelCommand = new RelayCommand(CancelExecute, CancelCanExecute);
        }

        public void LoadFrom(CardModel card)
        {
            if (card == null)
                return;

            Title = card.Title;
            Assignee = card.Assignee;
            StartDate = card.StartDate;
            DueDate = card.DueDate;
            Description = card.Description;
            Status = card.Status;

            Tags.Clear();
            foreach (var t in (card.TagsText ?? "") // card.Tages를 사용 null일시에 공백
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => x.Length > 0)) //Linq 필터 함수 wher(조건)
            {
                Tags.Add(t);
            }
        }

        public void ApplyTo(CardModel card)
        {
            if (card == null) 
                return;

            card.Title = Title;
            card.Assignee = Assignee;
            card.StartDate = StartDate;
            card.DueDate = DueDate;
            card.Description = Description;
            card.Status = Status;
            card.TagsText = string.Join(", ", Tags); 
            //string.join -> 여러 개의 문자열 합치는 함수(정적 메서드)
        }

        private void AddTagExecute(object parameter)
        {
            AddTag();
        }

        private bool AddTagCanExecute(object parameter)
        {
            return true;
        }

        private void RemoveTagExecute(object parameter)
        {
            RemoveTag(parameter as string);
        }

        private bool RemoveTagCanExecute(object parameter)
        {
            return true;
        }

        private void SaveExecute(object parameter)
        {
            Save();
        }

        private bool SaveCanExecute(object parameter)
        {
            if (IsReadOnly == true)
                return false;

            return string.IsNullOrWhiteSpace(Title) == false;
        }

        private void Save()
        {
            Result = new CardModel
            {
                Title = Title,
                Assignee = Assignee,
                StartDate = StartDate,
                DueDate = DueDate,
                Description = Description,
                Status = Status,
                TagsText = string.Join (", ", Tags)
            };

            if (RequestClose != null)
                RequestClose(true);
        }
        
        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(Title);
        }

        private void CancelExecute(object parameter)
        {
            if (RequestClose != null)
                RequestClose(false);
        }

        private bool CancelCanExecute(object parameter)
        {
            return true;
        }
        private void AddTag()
        {
            if (string.IsNullOrEmpty(TagInput))
                return;

            if(!Tags.Contains(TagInput))
                Tags.Add(TagInput.Trim());

            TagInput = "";
        }

        private void RemoveTag(string tag)
        {
            if (string.IsNullOrWhiteSpace(tag))
                return;
            Tags.Remove(tag);
        }

        private bool isReadOnly;
        public bool IsReadOnly
        {
            get { return isReadOnly; }
            set
            {
                if (isReadOnly == value) 
                    return;

                isReadOnly = value;
                OnPropertyChanged();
            }
        }

    }
}
