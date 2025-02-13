using Application.CustomExceptions;
using Application.Services.UserServices.Commands;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.UserServices
{
    public class UserService : IUserService
    {
        FileStorageHelper _fileStorage;

        public UserService(FileStorageHelper fileStorage)
        {
            _fileStorage = fileStorage;
        }

        public int AddUser(CreateUserCommand newUser)
        {
            User user = new User()
            {
                FirstName = newUser.FirstName,
                LastName = newUser.LastName,
                Age = newUser.Age,
                Email = newUser.Email
            };

            _fileStorage.WriteUser(user);
            return user.Id;
        }

        public bool DeleteUser(int id)
        {
            bool deleted = _fileStorage.DeleteUser(id);

            if (!deleted)
            {
                throw new NotFoundException($"User with id ({id}) not found");
            }

            return deleted;
        }

        public IEnumerable<User> GetAllUsers()
        {
            var users = _fileStorage.ReadAllUsers();

            return users;
        }

        public User GetUserById(int id)
        {
            var user = _fileStorage.GetUserById(id);

            if (user == null)
            {
                throw new NotFoundException($"User with id ({id}) not found");
            }

            return user;
        }

        public bool UpdateUser(int id, UpdateUserCommand newUser)
        {
            User user = new()
            {
                Id = id,
                FirstName = newUser.FirstName,
                LastName = newUser.LastName,
                Age = newUser.Age,
                Email = newUser.Email
            };

            bool updated = _fileStorage.UpdateUser(user);

            if (!updated)
            {
                throw new NotFoundException($"User with id ({id}) not found");
            }

            return updated;
        }

        public IEnumerable<User> Filter(string? firstName, string? lastName)
        {
            var filteredResult = _fileStorage.FilterByPredicate(user =>
                (string.IsNullOrEmpty(lastName) || user.LastName.Contains(lastName, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(firstName) || user.FirstName.Contains(firstName, StringComparison.OrdinalIgnoreCase))
            );

            return filteredResult;
        }
}
}
