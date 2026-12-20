using Microsoft.EntityFrameworkCore;
using ToDoList537.Models;

namespace ToDoList537.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
}
