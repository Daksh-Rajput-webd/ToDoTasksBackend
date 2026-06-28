using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ToDoTasksBackend.Models
{
    [Table("TaskMaster")]
    public class TaskItem
    {
        [Key]
        public Guid TaskMasterId { get; set; } = Guid.NewGuid();
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;
        [Required]
        public bool IsCompleted { get; set; } = false;
        [Required]
        public DateTime DueDate { get; set; }
        [Required]
        public bool IsStarred { get; set; } = false;
        [Required]
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public Category Category { get; set; }

        public Priority Priority { get; set; }
    }
}
