using ConsoleApp21.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp21.Services
{
    internal class UserService
    {
        private readonly IUserStorage _storage;
        private Dictionary<int, User> _users = new();

        public UserService(IUserStorage storage)
        {
            _storage = storage;
        }

        // Load() — грузит _users = storage.Load()
        public void Load()
        {
            _users = _storage.Load();
        }

        // Save() — storage.Save(_users)
        public void Save()
        {
            _storage.Save(_users);
        }

        // AddUser(int id, string name)
        // если id уже есть → false (и сообщение)
        // иначе добавить и сохранить
        public bool AddUser(int id, string name)
        {
            if (_users.ContainsKey(id))
            {
                Console.WriteLine($"User with id={id} already exists.");
                return false;
            }

            _users.Add(id, new User { Id = id, Name = name });
            Save();
            return true;
        }

        // GetAllUsers() — возвращает IEnumerable<User>
        public IEnumerable<User> GetAllUsers()
        {
            return _users.Values;
        }

        // TryGetUser(int id, out User user) — через TryGetValue
        public bool TryGetUser(int id, out User user)
        {
            return _users.TryGetValue(id, out user!);
        }

        // UpdateUserName(int id, string newName)
        // если нет → сообщение
        // если есть → обновить и сохранить
        public bool UpdateUserName(int id, string newName)
        {
            if (!_users.TryGetValue(id, out var user))
            {
                Console.WriteLine($"User with id={id} not found.");
                return false;
            }

            user.Name = newName;
            Save();
            return true;
        }

        // RemoveUser(int id)
        // если нет → сообщение
        // если есть → удалить и сохранить
        public bool RemoveUser(int id)
        {
            if (!_users.ContainsKey(id))
            {
                Console.WriteLine($"User with id={id} not found.");
                return false;
            }

            _users.Remove(id);
            Save();
            return true;
        }

        public IEnumerable<User> GetAllUsersSortedById()
        {
            return _users.Values.OrderBy(u => u.Id);
        }

        public IEnumerable<User> FindUsersByName(string namePart)
        {
            namePart = namePart.Trim();

            return _users.Values
                .Where(u => u.Name != null &&
                            u.Name.Contains(namePart, StringComparison.OrdinalIgnoreCase));
        }

    }
}
