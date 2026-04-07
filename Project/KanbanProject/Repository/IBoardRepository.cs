using KanbanProject.Models;
using System.Collections.Generic;

namespace KanbanProject.Repository
{
	public interface IBoardRepository
	{
		List<BoardCard> Load();
		void Save(List<BoardCard> data);
		List<BoardCard> LoadFromFile(string path);
		void CreateBackup();
		string GetLoadFilePath(string loadFilePath);
	}
}
