using Application.Services.UserServices.Commands;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.UserServices
{
    public interface IUserService
    {
        public User? GetUserById(int id);
        public int AddUser(CreateUserCommand newUser);
        public bool UpdateUser(int id, UpdateUserCommand newUser);
        public bool DeleteUser(int id);
        public IEnumerable<User> GetAllUsers();
        public IEnumerable<User> Filter(string? firstName, string? lastName);

    }
}
