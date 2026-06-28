using ToDoTasksBackend.DTOs;
using ToDoTasksBackend.Models;

namespace ToDoTasksBackend.Services
{
    public interface ITaskService
    {
        Task<List<TaskItem>> GetAllTasks();
        Task<List<TaskItem>> AddTask(AddTaskDTO item);
        Task<string> DeleteTask(Guid taskId);
        Task<string> MarkFavorite(Guid taskId);
        Task<string> MarkTaskClosed(Guid taskId);
    }
}
