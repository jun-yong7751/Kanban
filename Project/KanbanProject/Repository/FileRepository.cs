using KanbanProject.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace KanbanProject.Repository
{
	public class FileRepository : IBoardRepository
	{
		private readonly string _filePath;

		private JsonSerializerOptions _options = new JsonSerializerOptions
		{
			Converters = { new JsonStringEnumConverter() },
			IncludeFields = true,
			PropertyNameCaseInsensitive = true,
			WriteIndented = true
		};

		public FileRepository()
		{
			string baseDir = AppDomain.CurrentDomain.BaseDirectory;
			string dataDir = Path.Combine(baseDir, "Data");

			if (!Directory.Exists(dataDir))
				Directory.CreateDirectory(dataDir);

			_filePath = Path.Combine(dataDir, "board.json");
		}

		public List<BoardCard> Load()
		{
			if (!File.Exists(_filePath))
				return new List<BoardCard>();

			try
			{
				string json = File.ReadAllText(_filePath);

				var cards = JsonSerializer.Deserialize<List<BoardCard>>(json, _options)
							?? new List<BoardCard>();

				foreach (var card in cards)
					card.Tags = new ObservableCollection<string>(card.Tags);

				return cards;
			}
			catch
			{
				CreateBackup();
				throw;
			}
		}

		public void Save(List<BoardCard> cards)
		{
			string json = JsonSerializer.Serialize(cards, _options);
			File.WriteAllText(_filePath, json);
		}

		public List<BoardCard> LoadFromFile(string path)
		{
			try
			{
				string json = File.ReadAllText(path);

				var cards = JsonSerializer.Deserialize<List<BoardCard>>(json, _options);

				if (cards == null)
					throw new FileLoadException("파일 구조가 올바르지 않습니다.");

				foreach (var card in cards)
					card.Tags = new ObservableCollection<string>(card.Tags);

				return cards;
			}
			catch (Exception ex)
			{
				throw new FileLoadException("보드 파일을 불러오는 중 오류가 발생했습니다.", ex);
			}
		}

		public string GetLoadFilePath(string loadFilePath)
		{
			return Path.GetFileName(loadFilePath);
		}

		public void CreateBackup()
		{
			string baseDir = Path.GetDirectoryName(_filePath);
			string backupDir = Path.Combine(baseDir, "Backups");

			if (!Directory.Exists(backupDir))
				Directory.CreateDirectory(backupDir);

			string name = Path.GetFileNameWithoutExtension(_filePath);
			string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
			string backupPath = Path.Combine(backupDir, $"{name}_backup_{timestamp}.json");

			File.Copy(_filePath, backupPath, true);
		}

	}

}
