using Kanban.Commands;
using Kanban.Services;
using KanbanShared.DTOs;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace Kanban.ViewModels
{
    public class PendingUsersViewModel : BaseViewModel
    {
        public ICommand RefreshCommand { get; }
        public ICommand ApproveCommand { get; }

        public ObservableCollection<PendingUserItemViewModel> PendingUsers { get; } = new ObservableCollection<PendingUserItemViewModel>();

        private readonly AdminServerService adminServerService;

        public PendingUsersViewModel()
        {
            adminServerService = new AdminServerService();

            RefreshCommand = new RelayCommand(RefreshExecute, RefreshCanExecute);
            ApproveCommand = new RelayCommand(ApproveExecute, ApproveCanExecute);

            LoadPendingUsers();
        }

        private void RefreshExecute(object parameter)
        {
            LoadPendingUsers();
        }

        private bool RefreshCanExecute(object parameter)
        {
            return true;
        }

        private void ApproveExecute(object parameter)
        {
            PendingUserItemViewModel item = parameter as PendingUserItemViewModel;

            if (item == null)
                return;

            ApproveUserRequestDto requestDto = new ApproveUserRequestDto();
            requestDto.Id = item.Id;
            requestDto.Rank = item.SelectedRank;
            requestDto.IsAdmin = item.IsAdmin;

            BasicResponseDto responseDto = adminServerService.ApproveUser(requestDto);

            MessageBox.Show(responseDto.Message);

            if (responseDto.Success == true)
                LoadPendingUsers();
        }

        private bool ApproveCanExecute(object parameter)
        {
            return parameter is PendingUserItemViewModel;
        }

        private void LoadPendingUsers()
        {
            PendingUsersResponseDto responseDto = adminServerService.GetPendingUsers();

            if (responseDto == null)
            {
                MessageBox.Show("승인 대기 사용자 응답이 없습니다.");
                return;
            }

            if (responseDto.Success == false)
            {
                MessageBox.Show(responseDto.Message);
                return;
            }

            PendingUsers.Clear();

            if (responseDto.Users == null)
                return;

            foreach (PendingUserDto userDto in responseDto.Users)
            {
                PendingUserItemViewModel item = new PendingUserItemViewModel();
                item.Id = userDto.Id;
                item.UserId = userDto.UserId;
                item.Name = userDto.Name;
                item.IsAdmin = userDto.IsAdmin;
                item.SelectedRank = userDto.Rank;

                PendingUsers.Add(item);
            }
        }
    }
}