using ToDoTasksBackend.DTOs;
using ToDoTasksBackend.Models;

namespace ToDoTasksBackend.Services
{
    public interface IUserService
    {
        Task<Guid> RegisterUser(RegisterDTO newUser);
        Task<List<User>> GetAllUsers();
        Task<string> Login(LoginDTO userSignIn);
    }
}
