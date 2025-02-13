using Application.Services.UserServices;
using Application.Services.UserServices.Commands;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : Controller
    {
        IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<User>> GetUsers()
        {
            return Ok(_userService.GetAllUsers());
        }


        [HttpGet("{id:int}")]
        public ActionResult<User> GetUser(int id)
        {
            return Ok(_userService.GetUserById(id));
        }

        [HttpPost]
        public ActionResult AddUser(CreateUserCommand newUser)
        {
            return Ok(_userService.AddUser(newUser));
        }

        [HttpPut("{id:int}")]
        public ActionResult UpdateUser(int id, UpdateUserCommand newUser)
        {
            return Ok(_userService.UpdateUser(id, newUser));
        }

        [HttpDelete("{id:int}")]
        public ActionResult DeleteUser(int id)
        {
            return Ok(_userService.DeleteUser(id));
        }

        [HttpGet("error-demo")]
        public ActionResult ErrorDemo()
        {
            throw new Exception("Simulated unhandled exception");
        }

        [HttpGet("filter")]
        public ActionResult<IEnumerable<User>> FilterUsers([FromQuery] string? firstName, [FromQuery] string? lastName)
        {
            var filteredResult = _userService.Filter(firstName, lastName);

            return Ok(filteredResult);
        }
    }
}
