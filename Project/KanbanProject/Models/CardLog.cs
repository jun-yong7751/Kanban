using System;

namespace KanbanProject.Models
{
	public class CardLog
	{
		public int CardId { get; set; } 
		public DateTime Time { get; set; } = DateTime.Now;
		public string Type { get; set; }
		public string Message { get; set; }
	}
}