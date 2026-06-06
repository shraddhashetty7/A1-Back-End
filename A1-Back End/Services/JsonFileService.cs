using System.Text.Json;

namespace A1_BackEnd.Services
{
    public class JsonFileService
    {
        private readonly string _filePath;

        // Constructor
        public JsonFileService(string filePath)
        {
            _filePath = filePath;
        }

        // Read Data
        public List<T> ReadData<T>()
        {
            try
            {
                if (!File.Exists(_filePath))
                    return new List<T>();

                var json = File.ReadAllText(_filePath);

                return JsonSerializer.Deserialize<List<T>>(json)
                       ?? new List<T>();
            }
            catch
            {
                // If JSON is invalid or error occurs
                return new List<T>();
            }
        }

        // Write Data
        public void WriteData<T>(List<T> data)
        {
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, json);
        }
    }
}