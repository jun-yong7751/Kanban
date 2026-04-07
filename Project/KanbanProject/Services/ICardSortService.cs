using KanbanProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KanbanProject.Services
{
	public interface ICardSortService
	{
		IEnumerable<BoardCard> Apply(IEnumerable<BoardCard> source, string sortOption);
	}
}
