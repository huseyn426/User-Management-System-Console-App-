using ConsoleApp21.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConsoleApp21.Services
{
    internal class JsonUserStorage:IUserStorage
    {
        private readonly string _path = "users.json";

        public Dictionary<int, User> Load()
        {
            if (!File.Exists(_path))
                return new Dictionary<int, User>();

            string json = File.ReadAllText(_path);

            var users = JsonSerializer.Deserialize<Dictionary<int, User>>(json);

            return users ?? new Dictionary<int, User>();
        }

        public void Save(Dictionary<int, User> users)
        {
            string json = JsonSerializer.Serialize(users, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_path, json);
        }
    }
}
