using System;

namespace KanbanProject.Services
{
	public class CardFilterOptions
	{
		public string SelectedTagFilter { get; set; } = "All";
		public string SelectedPersonFilter { get; set; }
		public DateTime? StartDateFilter { get; set; }
		public DateTime? EndDateFilter { get; set; }
	}
}