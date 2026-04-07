namespace KanbanProject.Models
{
	public class AppSettings
	{
		public bool IsAutoArchiveEnabled { get; set; } = false;
		public int AutoArchiveDays { get; set; } = 30;
		public string LastSortOption { get; set; } = "사용자 정의";

		// 윈도우 관련
		public double WindowWidth { get; set; } = 1200;
		public double WindowHeight { get; set; } = 800;
		public System.Windows.WindowState WindowState { get; set; } = System.Windows.WindowState.Normal;
	}
}
