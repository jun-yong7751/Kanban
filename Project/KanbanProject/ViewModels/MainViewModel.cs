using KanbanProject.Commands;
using KanbanProject.Models;
using KanbanProject.Repository;
using KanbanProject.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;

namespace KanbanProject.ViewModels
{
	public class MainViewModel : BaseViewModel
	{
		// 필드 및 상수
		private readonly IBoardRepository _repo; // 보드 데이터 저장
		private readonly ISettingsRepository _appSettingRepository; // 앱 세팅 데이터 저장
		private readonly IPopupService _popupService; // 팝업
		private readonly IDialogService _dialogService; // 메시지박스
		private readonly ICardSortService _cardSortService; // 정렬
		private readonly ICardFilterService _cardFilterService; // 필터
		private readonly ICardService _cardService; // 카드 CRUD

		private const int MAX_HISTORY = 100;

		// Undo/Redo 스택
		private Stack<string> _undoStack = new Stack<string>();
		private Stack<string> _redoStack = new Stack<string>();

		private BoardCard _copiedCard;

		// 카드 컬렉션 프로퍼티
		public ObservableCollection<BoardCard> ToDoCards { get; set; } = new ObservableCollection<BoardCard>();
		public ObservableCollection<BoardCard> InProgressCards { get; set; } = new ObservableCollection<BoardCard>();
		public ObservableCollection<BoardCard> DoneCards { get; set; } = new ObservableCollection<BoardCard>();
		public ObservableCollection<BoardCard> ArchivedCards { get; set; } = new ObservableCollection<BoardCard>();

		private ObservableCollection<BoardCard> _cards;
		public ObservableCollection<BoardCard> Cards
		{
			get => _cards;
			set { _cards = value; OnPropertyChanged(); }
		}

		private ObservableCollection<BoardCard> _filteredCards;
		public ObservableCollection<BoardCard> FilteredCards
		{
			get => _filteredCards;
			set { _filteredCards = value; OnPropertyChanged(); }
		}

		// 필터 및 정렬 옵션 프로퍼티
		private ObservableCollection<string> _allTags = new ObservableCollection<string>();
		public ObservableCollection<string> AllTags
		{
			get => _allTags;
			set { _allTags = value; OnPropertyChanged(); }
		}

		private string _selectedTagFilter;
		public string SelectedTagFilter
		{
			get => _selectedTagFilter;
			set { _selectedTagFilter = value; OnPropertyChanged(); RefreshCards(); }
		}

		private string _selectedPersonFilter;
		public string SelectedPersonFilter
		{
			get => _selectedPersonFilter;
			set { _selectedPersonFilter = value; OnPropertyChanged(); RefreshCards(); }
		}

		private DateTime? _startDateFilter;
		public DateTime? StartDateFilter
		{
			get => _startDateFilter;
			set { _startDateFilter = value; OnPropertyChanged(); RefreshCards(); }
		}

		private DateTime? _endDateFilter;
		public DateTime? EndDateFilter
		{
			get => _endDateFilter;
			set { _endDateFilter = value; OnPropertyChanged(); RefreshCards(); }
		}

		public ObservableCollection<string> SortOptions { get; } =
			new ObservableCollection<string>
			{
				"사용자 정의",
				"마감일 빠른순",
				"마감일 늦은순",
				"제목 (가나다순)",
				"담당자명 (가나다순)"
			};

		private string _selectedSortOption;
		public string SelectedSortOption
		{
			get => _selectedSortOption;
			set
			{
				if(_selectedSortOption != value)
				{
					_selectedSortOption = value;
					OnPropertyChanged();

					if (_selectedSortOption == "사용자 정의")
						UpdateOrderFromColumns();

					_settings.LastSortOption = _selectedSortOption;
					_appSettingRepository.Save(_settings);

					RefreshCards();
				}
			}
		}

		// 선택된 카드 프로퍼티
		private BoardCard _selectedCard;
		public BoardCard SelectedCard
		{
			get => _selectedCard;
			set { if (_selectedCard != value) { _selectedCard = value; OnPropertyChanged(); } }
		}

		// 사용자 정보 저장 프로퍼티
		private AppSettings _settings;

		private bool _isAutoArchiveEnabled = false;
		public bool IsAutoArchiveEnabled
		{
			get => _settings.IsAutoArchiveEnabled;
			set
			{
				if (_settings.IsAutoArchiveEnabled != value)
				{
					_settings.IsAutoArchiveEnabled = value;
					OnPropertyChanged();
					OnPropertyChanged(nameof(AutoArchiveStatusText));
					_appSettingRepository.Save(_settings);
				}
			}
		}
		public int AutoArchiveDays
		{
			get => _settings.AutoArchiveDays;
			set
			{
				if (value >= 0 && _settings.AutoArchiveDays != value)
				{
					_settings.AutoArchiveDays = value;
					OnPropertyChanged();
					_appSettingRepository.Save(_settings);
				}
			}
		}
		public string AutoArchiveStatusText =>
			IsAutoArchiveEnabled ? "자동 보관 켜짐" : "자동 보관 꺼짐";
		public double WindowWidth
		{
			get => _settings.WindowWidth;
			set
			{
				if (_settings.WindowWidth != value)
				{
					_settings.WindowWidth = value;
					_appSettingRepository.Save(_settings);
				}
			}
		}
		public double WindowHeight
		{
			get => _settings.WindowHeight;
			set
			{
				if (_settings.WindowHeight != value)
				{
					_settings.WindowHeight = value;
					_appSettingRepository.Save(_settings);
				}
			}
		}
		public System.Windows.WindowState SavedWindowState
		{
			get => _settings.WindowState;
			set
			{
				if (_settings.WindowState != value)
				{
					_settings.WindowState = value;
					_appSettingRepository.Save(_settings);
				}
			}
		}

		// 로그 컬렉션
		public ObservableCollection<CardLog> AllLogs { get; set; } = new ObservableCollection<CardLog>();

		// 생성자
		public MainViewModel(IBoardRepository repo, ISettingsRepository appSettingRepository, IPopupService popupService, IDialogService dialogService, 
			ICardSortService cardSortService, ICardFilterService cardFilterService, ICardService cardService)
		{
			_repo = repo;
			_appSettingRepository = appSettingRepository;
			_popupService = popupService;
			_dialogService = dialogService;
			_cardSortService = cardSortService;
			_cardFilterService = cardFilterService;
			_cardService = cardService;

			_settings = _appSettingRepository.Load();

			IsAutoArchiveEnabled = _settings.IsAutoArchiveEnabled;
			AutoArchiveDays = _settings.AutoArchiveDays;
			SelectedSortOption = _settings.LastSortOption;

			Cards = new ObservableCollection<BoardCard>();
			_cardService.Initialize(Cards);

			LoadCards();
			RebuildAllTags();


			FilteredCards = new ObservableCollection<BoardCard>(Cards);
			SelectedSortOption = _settings.LastSortOption;

			// 카드 관리 커맨드
			AddCardCommand = new RelayCommand(_ => AddCard());
			DeleteCardCommand = new RelayCommand(card => DeleteCard(card as BoardCard));
			CopyCardCommand = new RelayCommand(_ => CopyCard());
			PasteCardCommand = new RelayCommand(_ => PasteCard());
			ArchiveCardCommand = new RelayCommand(card => ArchiveCard(card as BoardCard));

			// 보드 관리 커맨드
			ClearAllCommand = new RelayCommand(_ => ClearAll());
			LoadBoardCommand = new RelayCommand(_ => LoadBoard());
			ResetFilterCommand = new RelayCommand(_ => ResetFilter());
			UndoCommand = new RelayCommand(_ => Undo());
			RedoCommand = new RelayCommand(_ => Redo());

			// 팝업 커맨드
			OpenEditCommand = new RelayCommand(card => OpenEdit(card as BoardCard));
			OpenLogCommand = new RelayCommand(_ => OpenLog());
			OpenArchiveCommand = new RelayCommand(_ => OpenArchive());
			OpenArchiveSettingsCommand = new RelayCommand(_ => OpenArchiveSettings());

			// 기타 커맨드
			RefreshCards();
		}

		// 커맨드 프로퍼티
		public ICommand AddCardCommand { get; }
		public ICommand DeleteCardCommand { get; }
		public ICommand ResetFilterCommand { get; }
		public ICommand ArchiveCardCommand { get; }
		public ICommand ClearAllCommand { get; }
		public ICommand LoadBoardCommand { get; }
		public ICommand CopyCardCommand { get; }
		public ICommand PasteCardCommand { get; }
		public ICommand UndoCommand { get; }
		public ICommand RedoCommand { get; }
		public ICommand OpenEditCommand { get; }
		public ICommand OpenLogCommand { get; }
		public ICommand OpenArchiveCommand { get; }
		public ICommand OpenArchiveSettingsCommand { get; }

		// 팝업 관련 로직
		private void OpenArchive()
		{
			var vm = new ArchiveViewModel(this, _dialogService);
			_popupService.ShowArchivePopup(vm);
		}
		private void OpenLog()
		{
			var vm = new LogViewModel(this);
			_popupService.ShowLogPopup(vm);
		}
		private void OpenEdit(BoardCard card)
		{
			if (card == null) return;

			var editableCard = card.Clone();

			var vm = new EditViewModel(editableCard, AllTags, _dialogService);
			var result = _popupService.ShowEditPopup(vm);

			if (result == true)
			{
				SelectedCard = null;
				SaveUndo();
				EditCard(card, vm.EditingCard);
				RebuildAllTags();
				RefreshColumns();
			}
		}
		private void OpenArchiveSettings()
		{
			var vm = new ArchiveSettingsViewModel(this, _dialogService);
			_popupService.ShowArchiveSettingsPopup(vm);
		}

		// 카드 CRUD 및 이동
		private void AddCard()
		{
			SaveUndo();

			var vm = new EditViewModel(null, AllTags, _dialogService);
			var result = _popupService.ShowEditPopup(vm);

			if (result == true)
			{
				if (vm.EditingCard == null) return;
				var created = _cardService.Create(vm.EditingCard);
				AddLog(created.Id, "카드 생성", $"'{created.Title}' 카드 생성");
				SaveCards();
				RefreshCards();
				RebuildAllTags();
			}
		}
		public bool DeleteCard(BoardCard card)
		{
			if (card == null)
				return false;

			SaveUndo();

			if (_dialogService.ShowConfirmation(
				$"'{card.Title}' 카드를 삭제하시겠습니까?",
				"삭제 확인",
				MessageBoxButton.YesNo,
				MessageBoxImage.Warning) != MessageBoxResult.Yes)
			{
				return false;
			}

			_cardService.Delete(card);
			AddLog(card.Id, "카드 삭제", $"'{card.Title}' 카드 삭제");

			SaveCards();
			RefreshCards();
			RebuildAllTags();

			return true;
		}

		public void EditCard(BoardCard original, BoardCard edited)
		{
			if (original == null || edited == null) return;

			var changes = new System.Collections.Generic.List<string>();

			if (original.Title != edited.Title)
				changes.Add($"제목: '{original.Title}' → '{edited.Title}'");
			if (original.Assignee != edited.Assignee)
				changes.Add($"담당자: '{original.Assignee}' → '{edited.Assignee}'");
			if (original.Deadline != edited.Deadline)
				changes.Add($"마감일: {original.Deadline.ToString("yyyy-MM-dd")} → {edited.Deadline.ToString("yyyy-MM-dd")}");
			if (original.Content != edited.Content)
				changes.Add("본문 내용 변경");
			if ((original.Tags == null && edited.Tags != null) ||
				(original.Tags != null && edited.Tags != null && !original.Tags.SequenceEqual(edited.Tags)))
				changes.Add("태그 변경");
			if (original.Status != edited.Status)
				changes.Add($"상태: {original.Status} → {edited.Status}");

			if (changes.Count == 0) return;

			AddLog(original.Id, "카드 수정", $"'{original.Title}' 카드 수정 사항:\n" + string.Join("\n", changes));

			_cardService.Update(edited);

			SaveCards();
			RefreshCards();
		}
		public void MoveCard(int cardId, CardStatus targetStatus, int insertIndex)
		{
			var droppedCard = Cards.FirstOrDefault(c => c.Id == cardId);
			if (droppedCard == null) return;

			SaveUndo();

			var oldStatus = droppedCard.Status;

			droppedCard.Status = targetStatus;
			_cardService.Update(droppedCard, insertIndex);

			if (oldStatus != targetStatus)
			{
				AddLog(droppedCard.Id, "카드 수정", $"'{droppedCard.Title}' 카드 수정 사항:\n{oldStatus} → {targetStatus} 로 이동");
			}

			SaveCards();
			RefreshCards();
		}

		// 카드 복사/붙여넣기 로직
		private void CopyCard()
		{
			if (SelectedCard == null) return;
			_copiedCard = SelectedCard.Clone();
		}
		private void PasteCard()
		{
			if (_copiedCard == null) return;

			SaveUndo();
			var newCard = _cardService.Create(_copiedCard.Clone());

			AddLog(newCard.Id, "카드 생성", $"'{newCard.Title}' 카드 붙여넣기");

			SaveCards();
			RefreshCards();
		}

		// 아카이브 (보관함) 로직
		private void ArchiveCard(BoardCard card)
		{
			if (card == null) return;

			SaveUndo();

			var result = _dialogService.ShowConfirmation(
				$"'{card.Title}' 카드를 보관함으로 이동하시겠습니까?",
				"보관 확인",
				MessageBoxButton.YesNo,
				MessageBoxImage.Question);

			if (result == MessageBoxResult.Yes)
			{
				_cardService.Archive(card);
				AddLog(card.Id, "카드 보관", $"'{card.Title}' 카드 보관");

				SaveCards();
				RefreshCards();
			}
		}
		public void RestoreArchivedCard(BoardCard card)
		{
			if (card == null) return;

			SaveUndo();

			_cardService.Restore(card);

			AddLog(card.Id, "카드 복원", $"'{card.Title}' 카드 복원");

			SaveCards();
			RefreshCards();
		}
		public void ArchiveDoneCards()
		{
			if (!IsAutoArchiveEnabled) return;

			_cardService.AutoArchiveDoneCards(TimeSpan.FromDays(AutoArchiveDays));

			AddLog(0, "시스템", $"{AutoArchiveDays}일 이상 경과된 완료 카드 자동 보관");

			SaveCards();
			RefreshCards();
		}

		// 필터 및 정렬 로직
		public void RebuildAllTags()
		{
			var all = Cards
				.SelectMany(c => c.Tags ?? Enumerable.Empty<string>())
				.Where(t => !string.IsNullOrWhiteSpace(t))
				.Select(t => t.Trim())
				.Distinct(StringComparer.OrdinalIgnoreCase)
				.OrderBy(t => t)
				.ToList();

			AllTags.Clear();
			AllTags.Add("All");
			foreach (var tag in all) AllTags.Add(tag);
			AllTags.Add("None");

			if (string.IsNullOrWhiteSpace(SelectedTagFilter) || !AllTags.Contains(SelectedTagFilter))
				SelectedTagFilter = "All";
		}
		public void RefreshCards()
		{
			var opts = new CardFilterOptions
			{
				SelectedTagFilter = SelectedTagFilter,
				SelectedPersonFilter = SelectedPersonFilter,
				StartDateFilter = StartDateFilter,
				EndDateFilter = EndDateFilter
			};

			var filtered = _cardFilterService.Apply(Cards, opts);
			if (filtered == null)
				filtered = Cards;
			var sorted = _cardSortService.Apply(filtered, SelectedSortOption);

			FilteredCards = new ObservableCollection<BoardCard>(sorted);
			
			RefreshColumns();
		}
		public void ResetFilter()
		{
			SelectedTagFilter = "All";
			SelectedPersonFilter = null;
			StartDateFilter = null;
			EndDateFilter = null;
			RefreshCards();
		}
		public void UpdateOrderFromColumns()
		{
			int order = 0;

			foreach (var list in new[] { ToDoCards, InProgressCards, DoneCards })
			{
				foreach (var card in list)
				{
					card.Order = order++;

					var match = Cards.FirstOrDefault(c => c.Id == card.Id);
					if (match != null)
						match.Order = card.Order;
				}
			}
		}
		public void RefreshColumns()
		{
			ToDoCards.Clear();
			InProgressCards.Clear();
			DoneCards.Clear();
			ArchivedCards.Clear();

			if (FilteredCards == null || !FilteredCards.Any())
				return;

			foreach (var card in FilteredCards)
			{
				if (card.IsArchived)
				{
					ArchivedCards.Add(card);
				}
				else
				{
					switch (card.Status)
					{
						case CardStatus.ToDo: ToDoCards.Add(card); break;
						case CardStatus.InProgress: InProgressCards.Add(card); break;
						case CardStatus.Done: DoneCards.Add(card); break;
					}
				}
			}
		}

		// Undo/Redo 로직
		public void SaveUndo()
		{
			var snapshot = JsonSerializer.Serialize(Cards);

			if (_undoStack.Count > 0 && _undoStack.Peek() == snapshot)
				return;

			_undoStack.Push(snapshot);

			if (_undoStack.Count > MAX_HISTORY)
			{
				_undoStack = new Stack<string>(_undoStack.Reverse().Take(MAX_HISTORY).Reverse());
			}

			_redoStack.Clear();
		}
		private void Undo()
		{
			if (_undoStack.Count == 0) return;

			string current = JsonSerializer.Serialize(Cards);
			_redoStack.Push(current);
			AddLog(0, "시스템", "실행 취소");

			if (_redoStack.Count > MAX_HISTORY)
				_redoStack = new Stack<string>(_redoStack.Reverse().Take(MAX_HISTORY).Reverse());

			string prev = _undoStack.Pop();
			RestoreCardsFromJson(prev);

			SaveCards();
			RefreshCards();
			SelectedCard = null;
		}
		public void Redo()
		{
			if (_redoStack.Count == 0) return;

			string current = JsonSerializer.Serialize(Cards);
			_undoStack.Push(current);

			AddLog(0, "시스템", "다시 실행");

			if (_undoStack.Count > MAX_HISTORY)
				_undoStack = new Stack<string>(_undoStack.Reverse().Take(MAX_HISTORY).Reverse());

			string next = _redoStack.Pop();
			RestoreCardsFromJson(next);

			SaveCards();
			RefreshCards();
			SelectedCard = null;
		}
		private void RestoreCardsFromJson(string json)
		{
			var restored = JsonSerializer.Deserialize<ObservableCollection<BoardCard>>(json);
			if (restored == null) return;

			Cards.Clear();
			foreach (var c in restored)
				Cards.Add(c);
		}

		// 데이터 로드/저장 및 초기화
		public void SaveCards()
		{
			try
			{
				_repo.Save(Cards.ToList());
			}
			catch (IOException ex)
			{
				_dialogService.ShowConfirmation(
					$"보드 저장 중 오류:\n{ex.InnerException?.Message}",
					"저장 실패",
					MessageBoxButton.OK,
					MessageBoxImage.Error
				);
			}
		}
		private void LoadCards()
		{
			try
			{
				var loaded = _repo.Load();
				if (Cards == null)
					Cards = new ObservableCollection<BoardCard>();
				else
					Cards.Clear();

				foreach (var c in loaded)
					Cards.Add(c);

				ArchiveDoneCards();
			}
			catch (FileLoadException ex)
			{
				var result = _dialogService.ShowConfirmation(
					$"데이터 로드 오류:\n{ex.InnerException?.Message}\n\n" +
					$"백업 파일이 자동 생성되었습니다.\n" +
					$"새 파일로 시작할까요?",
					"로드 실패",
					MessageBoxButton.YesNo,
					MessageBoxImage.Warning
				);

				if (result == MessageBoxResult.Yes)
				{
					Cards = new ObservableCollection<BoardCard>();
				}
				else
				{
					Application.Current.Shutdown();
				}
			}
		}
		private void LoadBoard()
		{
			var dialog = new Microsoft.Win32.OpenFileDialog
			{
				Filter = "Kanban Board Files (*.json)|*.json",
				Title = "보드 파일 불러오기"
			};

			if (dialog.ShowDialog() != true)
				return;

			try
			{
				var loaded = _repo.LoadFromFile(dialog.FileName);

				SaveUndo();

				if (Cards == null)
					Cards = new ObservableCollection<BoardCard>(loaded);
				else
				{
					Cards.Clear();
					foreach (var c in loaded)
						Cards.Add(c);
				}

				SaveCards();

				ArchiveDoneCards();
				RefreshCards();
				RebuildAllTags();

				_dialogService.ShowMessage("보드가 성공적으로 불러와졌습니다.", "로드 완료");
				AddLog(0, "시스템", $"'{_repo.GetLoadFilePath(dialog.FileName)}' 보드 데이터 로드");
			}
			catch (FileLoadException ex)
			{
				_dialogService.ShowConfirmation($"보드 파일을 불러오는 중 오류:\n{ex.InnerException?.Message}",
								"로드 실패",
								MessageBoxButton.OK,
								MessageBoxImage.Error);
			}
		}
		private void ClearAll()
		{
			if (_cards.Count == 0)
			{
				_dialogService.ShowMessage("삭제할 카드가 없습니다.", "안내");
				return;
			}

			SaveUndo();

			var result = _dialogService.ShowConfirmation(
			"모든 보드 데이터를 삭제합니다.\n\n삭제 전 데이터 백업을 생성하시겠습니까?",
			"전체 삭제 확인",
			MessageBoxButton.YesNoCancel,
			MessageBoxImage.Warning);

			if (result == MessageBoxResult.Cancel)
				return;

			if (result == MessageBoxResult.Yes)
				_repo.CreateBackup();

			Cards.Clear();
			SaveCards();

			RebuildAllTags();

			AddLog(0, "시스템",
				result == MessageBoxResult.Yes ?
				"백업 파일 생성 및 보드 데이터 삭제"
				: "보드 데이터 삭제");

			_dialogService.ShowMessage(
				result == MessageBoxResult.Yes ?
				"모든 데이터가 삭제되었으며, 백업 파일이 생성되었습니다."
				: "모든 데이터가 삭제되었습니다.",
				"삭제 완료");

			ResetFilter();
			RefreshCards();
		}

		// 로그 관리
		public void AddLog(int cardId, string type, string message)
		{
			AllLogs.Add(new CardLog
			{
				CardId = cardId,
				Type = type,
				Message = message,
				Time = DateTime.Now
			});
		}

		// 기타 서포트
	}
}