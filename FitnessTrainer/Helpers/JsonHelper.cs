using System.IO;
using System.Text.Json;

namespace FitnessTrainer.Helpers
{
    public static class JsonHelper
    {
        public static List<T> ReadFromFile<T>(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return new List<T>();
            }

            string json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<T>();
            }

            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }

        public static void WriteToFile<T>(string filePath, List<T> data)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(data, options);

            File.WriteAllText(filePath, json);
        }
    }
}
