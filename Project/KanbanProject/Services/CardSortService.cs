using System.Collections.Generic;
using System.Linq;
using KanbanProject.Models;

namespace KanbanProject.Services
{
	public class CardSortService : ICardSortService
	{
		public IEnumerable<BoardCard> Apply(IEnumerable<BoardCard> source, string sortOption)
		{
			switch (sortOption)
			{
				case "마감일 빠른순":
					return source.OrderBy(c => c.Deadline);

				case "마감일 늦은순":
					return source.OrderByDescending(c => c.Deadline);

				case "제목 (가나다순)":
					return source.OrderBy(c => c.Title);

				case "담당자명 (가나다순)":
					return source.OrderBy(c => c.Assignee);

				case "사용자 정의":
				default:
					return source.OrderBy(c => c.Order);
			}
		}
	}
}