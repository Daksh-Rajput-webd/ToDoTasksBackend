using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDoTasksBackend.DTOs;
using ToDoTasksBackend.Models;
using ToDoTasksBackend.Services;

namespace ToDoTasksBackend.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TaskController(ITaskService taskSvc)
        {
            _taskService = taskSvc;
        }

        [HttpGet("get-all-tasks")]
        public async Task<List<TaskItem>> GetUserTasks()
        {
            return await _taskService.GetAllTasks();
        }

        [HttpPost("add-task")]
        public async Task<List<TaskItem>> AddTask(AddTaskDTO taskItem)
        {
            return await _taskService.AddTask(taskItem);
        }

        [HttpDelete("{taskId}")]
        public async Task<string> DeleteTask(Guid taskId)
        {
            return await _taskService.DeleteTask(taskId);
        }

        [HttpPut("favorite/{taskId}")]
        public async Task<string> MarkTaskStarred(Guid taskId)
        {
            return await _taskService.MarkFavorite(taskId);
        }

        [HttpPut("close/{taskId}")]
        public async Task<string> MarkTaskComplete(Guid taskId)
        {
            return await _taskService.MarkTaskClosed(taskId);
        }


    }
}
