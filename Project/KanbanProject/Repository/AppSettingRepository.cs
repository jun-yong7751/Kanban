using KanbanProject.Models;
using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace KanbanProject.Repository
{
	public class AppSettingRepository : ISettingsRepository
	{
		private readonly string _filePath =
		Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "appsettings.json");

		private JsonSerializerOptions _options = new JsonSerializerOptions
		{
			Converters = { new JsonStringEnumConverter() },
			WriteIndented = true
		};

		public AppSettings Load()
		{
			if (!File.Exists(_filePath))
				return new AppSettings();

			string json = File.ReadAllText(_filePath);
			return JsonSerializer.Deserialize<AppSettings>(json, _options);
		}

		public void Save(AppSettings data)
		{
			string json = JsonSerializer.Serialize(data, _options);
			File.WriteAllText(_filePath, json);
		}

	}
}
