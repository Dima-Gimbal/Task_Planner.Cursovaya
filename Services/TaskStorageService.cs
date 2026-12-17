using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace Task_Planner.Cursovaya
{
    public class TaskStorageService
    {
        private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

        public void Save(string filePath, List<TaskBase> tasks)
        {
            string json = JsonSerializer.Serialize(tasks, _options);
            File.WriteAllText(filePath, json);

        }

        public List<TaskBase> Load(string filePath)
        {
            if (!File.Exists(filePath))
                return new List<TaskBase>();
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<TaskBase>>(json, _options) ?? new List<TaskBase>();

            throw new NotImplementedException();
        }
    }
}
