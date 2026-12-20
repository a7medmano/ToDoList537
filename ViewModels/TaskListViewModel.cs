using ToDoList537.Models;

namespace ToDoList537.ViewModels;

public class TaskListViewModel
{
    public DateTime? DeadlineDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 5;
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public List<TaskItem> Tasks { get; set; } = [];
}
