using Kanban.Commands;
using Kanban.Services;
using KanbanShared.DTOs;
using System;
using System.Windows;
using System.Windows.Input;

namespace Kanban.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        public event Action LoginSuccess;
        public event Action RequestOpenRegister;

        public ICommand LoginCommand { get; }
        public ICommand ShowRegisterCommand { get; }

        private readonly AuthServerService authServerService;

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

        public LoginViewModel()
        {
            authServerService = new AuthServerService();

            LoginCommand = new RelayCommand(LoginExecute, LoginCanExecute);
            ShowRegisterCommand = new RelayCommand(ShowRegisterExecute, ShowRegisterCanExecute);
        }

        private void LoginExecute(object parameter)
        {
            LoginRequestDto requestDto = new LoginRequestDto();
            requestDto.Id = UserId;
            requestDto.Password = Password;

            LoginResponseDto responseDto = authServerService.Login(requestDto);

            Message = responseDto.Message;

            if (responseDto.Success == false)
            {
                MessageBox.Show(responseDto.Message);
                return;
            }

            UserSession.UserId = responseDto.UserId;
            UserSession.Name = responseDto.Name;
            UserSession.Rank = responseDto.Rank;
            UserSession.IsAdmin = responseDto.IsAdmin;

            MessageBox.Show(responseDto.Message);

            if (LoginSuccess != null)
                LoginSuccess();
        }

        private bool LoginCanExecute(object parameter)
        {
            return true;
        }

        private void ShowRegisterExecute(object parameter)
        {
            if (RequestOpenRegister != null)
                RequestOpenRegister();
        }

        private bool ShowRegisterCanExecute(object parameter)
        {
            return true;
        }
    }
}