using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDoTasksBackend.DTOs;
using ToDoTasksBackend.Models;
using ToDoTasksBackend.Services;

namespace ToDoTasksBackend.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;        
        }

        [HttpPost("add-user")]
        public async Task<Guid> RegisterUser(RegisterDTO newUser)
        {
            return await _userService.RegisterUser(newUser);
        }

        [Authorize]
        [HttpGet("get-all-users")]
        public async Task<List<User>> GetAllUsers()
        {
            return await _userService.GetAllUsers();
        }

        [HttpPost("login-user")]
        public async Task<string> SignIn(LoginDTO signInUser)
        {
            return await _userService.Login(signInUser);
        }
    }
}
