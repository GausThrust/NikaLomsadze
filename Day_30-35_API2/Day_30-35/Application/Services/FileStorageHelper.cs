using Domain;
using Domain.Models;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Application.Services
{
    public class FileStorageHelper
    {
        private readonly string _path;
        public FileStorageHelper(IOptions<ConnectionString> path)
        {
            _path = path.Value.PathToDB;
        }

        private int GetNextId(IEnumerable<User> usersData)
        {
            int maxId = 0;

            if (usersData.Any())
            {
                maxId = usersData.Select(user => user.Id).Max();
            }

            return maxId + 1;
        }

        public User GetUserById(int id)
        {
            return ReadAllUsers().FirstOrDefault(user => user.Id == id);
        }

        public IEnumerable<User> ReadAllUsers()
        {
            var json = File.ReadAllText(_path);
            return JsonSerializer.Deserialize<List<User>>(json)!;
        }

        public int WriteUser(User newUser)
        {
            var data = ReadAllUsers();
            newUser.Id = GetNextId(data);
            var updated = data.Append(newUser);
            WriteAllUsers(updated);

            return newUser.Id;
        }

        public bool UpdateUser(User updatedUser)
        {
            var data = ReadAllUsers();
            var oldUser = data.FirstOrDefault(x => x.Id == updatedUser.Id);

            if (oldUser == null)
            {
                return false;
            }

            int index = data.ToList().FindIndex(user => user.Id == oldUser.Id);
            var userList = data.ToList();
            userList[index] = updatedUser;

            WriteAllUsers(userList);

            return true;
        }
        private void WriteAllUsers(IEnumerable<User> users)
        {
            var json = JsonSerializer.Serialize(users);
            File.WriteAllText(_path, json);
        }

        public bool DeleteUser(int id)
        {
            var users = ReadAllUsers();
            var userToDelete = users.FirstOrDefault(user => user.Id == id);

            if (userToDelete == null)
            {
                return false;
            }

            users.ToList().Remove(userToDelete);
            WriteAllUsers(users);

            return true;
        }

        public IEnumerable<User> FilterByPredicate(Func<User, bool> filterPredicate)
        {
            var data = ReadAllUsers();

            var filteredResult = data.Where(filterPredicate);

            return filteredResult;
        }

    }
}
