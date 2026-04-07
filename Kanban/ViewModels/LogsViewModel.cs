using Kanban.Commands;
using Kanban.Models;
using Kanban.Services;
using KanbanShared.DTOs;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace Kanban.ViewModels
{
    public class LogsViewModel : BaseViewModel
    {
        public event Action<bool?> RequestClose;

        public ICommand RefreshCommand { get; }
        public ICommand CloseCommand { get; }

        public ObservableCollection<CardLogModel> Logs { get; } = new ObservableCollection<CardLogModel>();

        private readonly CardServerService cardServerService;

        public LogsViewModel()
        {
            cardServerService = new CardServerService();

            RefreshCommand = new RelayCommand(RefreshExecute, RefreshCanExecute);
            CloseCommand = new RelayCommand(CloseExecute, CloseCanExecute);

            Load();
        }

        private void Load()
        {
            GetCardLogsResponseDto responseDto = cardServerService.GetCardLogs();

            if (responseDto == null)
            {
                MessageBox.Show("로그 응답이 없습니다.");
                return;
            }

            if (responseDto.Success == false)
            {
                MessageBox.Show(responseDto.Message);
                return;
            }

            Logs.Clear();

            if (responseDto.Logs == null)
                return;

            foreach (CardLogDto logDto in responseDto.Logs)
            {
                CardLogModel log = new CardLogModel();
                log.Id = logDto.Id;
                log.CardId = logDto.CardId;
                log.Title = logDto.Title;
                log.Action = logDto.Action;
                log.FromStatus = logDto.FromStatus;
                log.ToStatus = logDto.ToStatus;
                log.Message = logDto.Message;
                log.CreatedAt = logDto.CreatedAt;

                Logs.Add(log);
            }
        }

        private void RefreshExecute(object parameter)
        {
            Load();
        }

        private bool RefreshCanExecute(object parameter)
        {
            return true;
        }

        private void CloseExecute(object parameter)
        {
            if (RequestClose != null)
                RequestClose(true);
        }

        private bool CloseCanExecute(object parameter)
        {
            return true;
        }
    }
}