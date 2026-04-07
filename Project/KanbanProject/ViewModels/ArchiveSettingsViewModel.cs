using KanbanProject.Commands;
using KanbanProject.Services;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace KanbanProject.ViewModels
{
	public class ArchiveSettingsViewModel : BaseViewModel
	{
		private readonly MainViewModel _mainVm;
		private readonly IDialogService _dialogService;
		public ArchiveSettingsViewModel(MainViewModel mainVm, IDialogService dialogService)
		{
			_mainVm = mainVm;
			_dialogService = dialogService;

			IsAutoArchiveEnabled = _mainVm.IsAutoArchiveEnabled;
			AutoArchiveDays = _mainVm.AutoArchiveDays;

			ApplyCommand = new RelayCommand(_ => ApplySettings());
			CancelCommand = new RelayCommand(_=>Cancel());
		}
		public event Action<bool> RequestClose;

		private bool _isAutoArchiveEnabled;
		public bool IsAutoArchiveEnabled
		{
			get => _isAutoArchiveEnabled;
			set { _isAutoArchiveEnabled = value; OnPropertyChanged(); }
		}

		private int _autoArchiveDays;
		public int AutoArchiveDays
		{
			get => _autoArchiveDays;
			set { _autoArchiveDays = value; OnPropertyChanged(); }
		}

		public ICommand ApplyCommand { get; }
		public ICommand CancelCommand {  get; }

		private void ApplySettings()
		{
			if (IsAutoArchiveEnabled && AutoArchiveDays <= 0)
			{
				_dialogService.ShowConfirmation("자동보관 기준일을 1 이상 입력해주세요.", "입력 오류", MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			_mainVm.IsAutoArchiveEnabled = IsAutoArchiveEnabled;
			_mainVm.AutoArchiveDays = AutoArchiveDays;

			if (IsAutoArchiveEnabled)
				_mainVm.ArchiveDoneCards();

			RequestClose?.Invoke(true);
		}
		private void Cancel() => RequestClose?.Invoke(false);
	}
}
