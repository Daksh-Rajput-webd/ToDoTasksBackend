using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ToDoTasksBackend.Data;
using ToDoTasksBackend.DTOs;
using ToDoTasksBackend.Models;

namespace ToDoTasksBackend.Services
{
    public class TaskService : ITaskService
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
        public TaskService(DataContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<List<TaskItem>> GetAllTasks()
        {
            return await _context.TaskMaster.ToListAsync();
        }

        public async Task<List<TaskItem>> AddTask(AddTaskDTO item)
        {
            TaskItem task = _mapper.Map<TaskItem>(item);
            await _context.TaskMaster.AddAsync(task);
            await _context.SaveChangesAsync();
            return await _context.TaskMaster.ToListAsync();
        }

        public async Task<string> DeleteTask(Guid taskId)
        {
            var taskItemToDelete = await _context.TaskMaster.FindAsync(taskId);

            if (taskItemToDelete == null)
            {
                throw new Exception("Task not found");
            }

            _context.TaskMaster.Remove(taskItemToDelete);
            await _context.SaveChangesAsync();
            return "Task was Deleted";
        }

        public async Task<string> MarkFavorite(Guid taskId)
        {
            var taskItem = await _context.TaskMaster.FindAsync(taskId);
            if (taskItem == null)
            {
                throw new Exception("Task not found!");
            }

            taskItem.IsStarred = true;
            await _context.SaveChangesAsync();

            return "Task was marked as Favorite";
        }

        public async Task<string> MarkTaskClosed(Guid taskId)
        {
            var taskItem = await _context.TaskMaster.FindAsync(taskId);

            if (taskItem == null)
            {
                throw new Exception("Task not found!");
            }

            taskItem.IsCompleted = true; // assuming your model has IsCompleted
            await _context.SaveChangesAsync();

            return "Task was marked as Closed";
        }
    }
}
