using Microsoft.EntityFrameworkCore;
using ToDoTasksBackend.Models;

namespace ToDoTasksBackend.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<TaskItem> TaskMaster => Set<TaskItem>();
        public DbSet<User> UserMaster => Set<User>();
    }
}