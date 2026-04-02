using System.IO;
using System.Text.Json;

namespace WpfApp2
{
    public class PlayerSaver : ISaveList<GameSave>
    {
        public GameSave Load(string path)
        {
            if (!File.Exists(path))
            {
                return new GameSave();
            }

            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<GameSave>(json) ?? new GameSave();
        }

        public void Save(GameSave data, string path)
        {
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(path, json);
        }
    }
}