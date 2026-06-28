using System.ComponentModel.DataAnnotations;
using ToDoTasksBackend.Models;

namespace ToDoTasksBackend.DTOs
{
    public class AddTaskDTO
    {
        public string Title { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public bool IsStarred { get; set; }
        public Category Category { get; set; }
        public Priority Priority { get; set; }
    }
}
