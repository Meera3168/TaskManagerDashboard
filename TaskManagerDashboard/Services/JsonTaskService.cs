using System.Collections.Generic;
using TaskManagerDashboard.Model;
using System.IO;
using Newtonsoft.Json;

namespace TaskManagerDashboard.Services
{
    public class JsonTaskService
    {
        private readonly string _filePath = "tasks.json";

        public void SaveTasks(IEnumerable<TaskItem> tasks)
        {
            string json = JsonConvert.SerializeObject(tasks, Formatting.Indented);
            File.WriteAllText(_filePath, json);
        }

        public List<TaskItem> LoadTasks()
        {
            if (!File.Exists(_filePath))
                return new List<TaskItem>();

            string json = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<TaskItem>>(json)
                   ?? new List<TaskItem>();
        }
    }
}

