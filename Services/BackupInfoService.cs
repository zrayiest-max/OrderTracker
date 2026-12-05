using System.Text.Json;
using OrderTracker.Models;

namespace OrderTracker.Services
{
    public class BackupInfoService
    {
        private readonly string _filePath =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "OrderTracker",
                "backup_info.json"
            );

        public void Save(BackupInfo info)
        {
            string json = JsonSerializer.Serialize(
                info,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(_filePath, json);
        }

        public BackupInfo? Load()
        {
            if (!File.Exists(_filePath))
                return null;

            string json = File.ReadAllText(_filePath);

            return JsonSerializer.Deserialize<BackupInfo>(json);
        }
    }
}