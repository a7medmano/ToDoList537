using System.ComponentModel.DataAnnotations;

namespace ToDoList537.Models;

public class TaskItem
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    public DateTime Deadline { get; set; }

    [StringLength(200)]
    public string? StoredFileName { get; set; }

    [StringLength(260)]
    public string? OriginalFileName { get; set; }

    public long? FileSize { get; set; }
}
