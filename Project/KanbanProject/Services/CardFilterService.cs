using System;
using System.Collections.Generic;
using System.Linq;
using KanbanProject.Models;

namespace KanbanProject.Services
{
	public class CardFilterService : ICardFilterService
	{
		public IEnumerable<BoardCard> Apply(IEnumerable<BoardCard> source, CardFilterOptions opts)
		{
			IEnumerable<BoardCard> filtered = source?.Where(c => c != null && !c.IsArchived) ?? Enumerable.Empty<BoardCard>();

			// 태그 필터
			if (opts.SelectedTagFilter == "None")
			{
				filtered = filtered.Where(c =>
					c.Tags == null ||
					c.Tags.Count == 0 ||
					c.Tags.All(t => string.IsNullOrWhiteSpace(t))
				);
			}
			else if (opts.SelectedTagFilter != "All")
			{
				filtered = filtered.Where(c =>
					c.Tags != null &&
					c.Tags.Any(t => t.Equals(opts.SelectedTagFilter, StringComparison.OrdinalIgnoreCase))
				);
			}

			// 담당자 필터
			if (!string.IsNullOrEmpty(opts.SelectedPersonFilter))
			{
				filtered = filtered.Where(c =>
					!string.IsNullOrEmpty(c.Assignee) &&
					c.Assignee.IndexOf(opts.SelectedPersonFilter, StringComparison.OrdinalIgnoreCase) >= 0
				);
			}

			// 날짜 범위 필터
			if (opts.StartDateFilter.HasValue)
			{
				filtered = filtered.Where(c => c.Deadline >= opts.StartDateFilter.Value);
			}

			if (opts.EndDateFilter.HasValue)
			{
				filtered = filtered.Where(c => c.Deadline <= opts.EndDateFilter.Value);
			}

			return filtered;
		}
	}
}