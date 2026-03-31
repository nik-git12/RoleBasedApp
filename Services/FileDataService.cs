using RoleBasedApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RoleBasedApp.Services
{
    public class FileDataService
    {
        // Пути относительно папки с исполняемым файлом
        private readonly string _usersFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Services", "users.txt");
        private readonly string _requestsFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Services", "requests.txt");

        // ----- Пользователи -----
        public List<User> LoadUsers()
        {
            var users = new List<User>();
            if (!File.Exists(_usersFilePath))
                return users;

            var lines = File.ReadAllLines(_usersFilePath);
            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length == 5)
                {
                    users.Add(new User
                    {
                        Id = int.Parse(parts[0]),
                        Login = parts[1],
                        PasswordHash = parts[2],
                        Role = parts[3],
                        IsBlocked = bool.Parse(parts[4])
                    });
                }
            }
            return users;
        }

        // Загрузка с возвратом времени последнего изменения
        public List<User> LoadUsers(out DateTime lastWriteTime)
        {
            lastWriteTime = GetUsersLastWriteTime();
            return LoadUsers();
        }

        public DateTime GetUsersLastWriteTime()
        {
            return File.Exists(_usersFilePath) ? File.GetLastWriteTime(_usersFilePath) : DateTime.MinValue;
        }

        public void SaveUsers(List<User> users)
        {
            var lines = users.Select(u => $"{u.Id}|{u.Login}|{u.PasswordHash}|{u.Role}|{u.IsBlocked}");
            // Эксклюзивная блокировка при записи
            using (var fs = new FileStream(_usersFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var sw = new StreamWriter(fs))
            {
                foreach (var line in lines)
                    sw.WriteLine(line);
            }
        }

        // Сохранение с проверкой конфликта
        public bool TrySaveUsersWithCheck(List<User> users, DateTime expectedLastWriteTime, out string conflictMessage)
        {
            conflictMessage = null;
            var currentTime = GetUsersLastWriteTime();
            if (currentTime != expectedLastWriteTime)
            {
                conflictMessage = "Данные пользователей были изменены другим пользователем.";
                return false;
            }

            try
            {
                SaveUsers(users);
                return true;
            }
            catch (IOException ex)
            {
                conflictMessage = $"Ошибка доступа к файлу: {ex.Message}";
                return false;
            }
        }

        // ----- Заявки -----
        public List<Request> LoadRequests()
        {
            var requests = new List<Request>();
            if (!File.Exists(_requestsFilePath))
                return requests;

            var lines = File.ReadAllLines(_requestsFilePath);
            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length == 6)
                {
                    requests.Add(new Request
                    {
                        Id = int.Parse(parts[0]),
                        ClientId = int.Parse(parts[1]),
                        ClientLogin = parts[2],
                        Description = parts[3],
                        Status = parts[4],
                        CreatedAt = DateTime.Parse(parts[5])
                    });
                }
            }
            return requests;
        }

        public List<Request> LoadRequests(out DateTime lastWriteTime)
        {
            lastWriteTime = GetRequestsLastWriteTime();
            return LoadRequests();
        }

        public DateTime GetRequestsLastWriteTime()
        {
            return File.Exists(_requestsFilePath) ? File.GetLastWriteTime(_requestsFilePath) : DateTime.MinValue;
        }

        public void SaveRequests(List<Request> requests)
        {
            var lines = requests.Select(r => $"{r.Id}|{r.ClientId}|{r.ClientLogin}|{r.Description}|{r.Status}|{r.CreatedAt}");
            using (var fs = new FileStream(_requestsFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var sw = new StreamWriter(fs))
            {
                foreach (var line in lines)
                    sw.WriteLine(line);
            }
        }

        public bool TrySaveRequestsWithCheck(List<Request> requests, DateTime expectedLastWriteTime, out string conflictMessage)
        {
            conflictMessage = null;
            var currentTime = GetRequestsLastWriteTime();
            if (currentTime != expectedLastWriteTime)
            {
                conflictMessage = "Данные заявок были изменены другим пользователем.";
                return false;
            }

            try
            {
                SaveRequests(requests);
                return true;
            }
            catch (IOException ex)
            {
                conflictMessage = $"Ошибка доступа к файлу: {ex.Message}";
                return false;
            }
        }
    }
}