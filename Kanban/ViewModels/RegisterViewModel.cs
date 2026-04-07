using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Kanban.Commands;
using Kanban.Services;
using KanbanShared.DTOs;
using KanbanShared.Enums;

namespace Kanban.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        public event Action RegisterSuccess;

        public ICommand RegisterCommand { get; }

        public ObservableCollection<UserRank> RankOptions { get; } = new ObservableCollection<UserRank>
        {
                UserRank.Researcher, // 연구원
                UserRank.Junior,     // 주임
                UserRank.Associate,  // 전임
                UserRank.Senior,     // 선임
                UserRank.Chief,      // 책임
                UserRank.Principal   // 수석
        };

        private readonly AuthServerService AuthServerService;

        private UserRank selectedRank = UserRank.Researcher;
        public UserRank SelectedRank
        {
            get { return selectedRank; }
            set
            {
                if(selectedRank == value)
                    return;

                selectedRank = value;
                OnPropertyChanged();
            }
        }

        private string userId;
        public string UserId
        {
            get { return userId; }
            set
            {
                if (userId == value)
                    return;

                userId = value;
                OnPropertyChanged();
            }
        }

        private string password;
        public string Password
        {
            get { return password; }
            set
            {
                if (password == value)
                    return;

                password = value;
                OnPropertyChanged();
            }
        }

        private string name;
        public string Name
        {
            get { return name; }
            set
            {
                if (name == value)
                    return;

                name = value;
                OnPropertyChanged();
            }
        }

        private string message;
        public string Message
        {
            get { return message; }
            set
            {
                if (message == value)
                    return;

                message = value;
                OnPropertyChanged();
            }
        }

        public RegisterViewModel()
        {
            AuthServerService = new AuthServerService();
            RegisterCommand = new RelayCommand(RegisterExecute, RegisterCanExecute);
        }

        private void RegisterExecute(object parameter)
        {
            RegisterRequestDto requestDto = new RegisterRequestDto();
            requestDto.Id = UserId;
            requestDto.Password = Password;
            requestDto.Name = Name;
            requestDto.Rank = SelectedRank;

            BasicResponseDto responseDto = AuthServerService.Register(requestDto);

            if (responseDto == null)
            {
                Message = "서버 응답이 없습니다.";
                MessageBox.Show(Message);
                return;
            }

            Message = responseDto.Message;
            MessageBox.Show(responseDto.Message);

            if (responseDto.Success == true)
            {
                MessageBox.Show("회원가입 완료\n관리자 승인 후 로그인 가능합니다.");
                if(RegisterSuccess != null)
                    RegisterSuccess();
            }
        }

        private bool RegisterCanExecute(object parameter)
        {
           if (string.IsNullOrWhiteSpace(UserId) == true)
                return false;

           if (string.IsNullOrWhiteSpace (Password) == true) 
                return false;

           if (string.IsNullOrWhiteSpace(Name) == true) 
                return false;

           return true;
        }
    }
}