using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoList537.Data;
using ToDoList537.Models;
using ToDoList537.ViewModels;

namespace ToDoList537.Controllers;

public class TasksController(AppDbContext db, IWebHostEnvironment environment) : Controller
{
    // Accept any file type. Files are stored outside wwwroot and served only through Download().
    private const long MaxFileSize = 25 * 1024 * 1024;

    public async Task<IActionResult> Index(DateTime? deadlineDate, int page = 1, int pageSize = 5)
    {
        pageSize = pageSize is 5 or 10 or 20 ? pageSize : 5;
        var query = db.Tasks.AsNoTracking().AsQueryable();

        if (deadlineDate.HasValue)
        {
            var start = deadlineDate.Value.Date;
            var end = start.AddDays(1);
            query = query.Where(t => t.Deadline >= start && t.Deadline < end);
        }

        var total = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);
        page = Math.Max(1, Math.Min(page, Math.Max(1, totalPages)));

        var vm = new TaskListViewModel
        {
            DeadlineDate = deadlineDate,
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            Tasks = await query.OrderBy(t => t.Deadline)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync()
        };
        return View(vm);
    }

    [HttpGet]
    public IActionResult Create() => View(new TaskItem { Deadline = DateTime.Now.AddDays(1) });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskItem model, IFormFile? upload)
    {
        ValidateDeadline(model);
        var fileName = await SaveUpload(upload);
        if (upload is not null && fileName is null) ModelState.AddModelError("upload", "The file is empty or exceeds the 25 MB limit.");

        if (!ModelState.IsValid)
        {
            if (fileName is not null) DeletePhysicalFile(fileName);
            return View(model);
        }

        if (fileName is not null)
        {
            model.StoredFileName = fileName;
            model.OriginalFileName = Path.GetFileName(upload!.FileName);
            model.FileSize = upload.Length;
        }

        db.Tasks.Add(model);
        await db.SaveChangesAsync();
        TempData["Success"] = "Task created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await db.Tasks.FindAsync(id);
        return task is null ? NotFound() : View(task);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TaskItem model, IFormFile? upload)
    {
        if (id != model.Id) return BadRequest();
        var existing = await db.Tasks.FindAsync(id);
        if (existing is null) return NotFound();

        ValidateDeadline(model);
        string? newStoredFile = null;
        if (upload is not null)
        {
            newStoredFile = await SaveUpload(upload);
            if (newStoredFile is null) ModelState.AddModelError("upload", "The file is empty or exceeds the 25 MB limit.");
        }

        if (!ModelState.IsValid)
        {
            if (newStoredFile is not null) DeletePhysicalFile(newStoredFile);
            model.StoredFileName = existing.StoredFileName;
            model.OriginalFileName = existing.OriginalFileName;
            model.FileSize = existing.FileSize;
            return View(model);
        }

        existing.Title = model.Title;
        existing.Description = model.Description;
        existing.Deadline = model.Deadline;

        if (newStoredFile is not null)
        {
            var oldFile = existing.StoredFileName;
            existing.StoredFileName = newStoredFile;
            existing.OriginalFileName = Path.GetFileName(upload!.FileName);
            existing.FileSize = upload.Length;
            await db.SaveChangesAsync();
            DeletePhysicalFile(oldFile);
        }
        else
        {
            await db.SaveChangesAsync();
        }

        TempData["Success"] = "Task updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await db.Tasks.FindAsync(id);
        if (task is null) return NotFound();

        db.Tasks.Remove(task);
        await db.SaveChangesAsync();
        DeletePhysicalFile(task.StoredFileName);
        TempData["Success"] = "Task deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Download(int id)
    {
        var task = await db.Tasks.FindAsync(id);
        if (task?.StoredFileName is null || task.OriginalFileName is null)
        {
            TempData["Error"] = "No file is attached to this task.";
            return RedirectToAction(nameof(Index));
        }

        var path = Path.Combine(environment.ContentRootPath, "App_Data", "TaskFiles", task.StoredFileName);
        if (!System.IO.File.Exists(path))
        {
            TempData["Error"] = "The requested file could not be found.";
            return RedirectToAction(nameof(Index));
        }

        return PhysicalFile(path, "application/octet-stream", task.OriginalFileName);
    }

    private void ValidateDeadline(TaskItem model)
    {
        if (model.Deadline == default)
            ModelState.AddModelError(nameof(model.Deadline), "Please choose a deadline.");
        else if (model.Deadline <= DateTime.Now)
            ModelState.AddModelError(nameof(model.Deadline), "Deadline must be in the future.");
    }

    private async Task<string?> SaveUpload(IFormFile? upload)
    {
        if (upload is null) return null;
        if (upload.Length == 0 || upload.Length > MaxFileSize) return null;

        // Keep uploads outside wwwroot so HTML/SVG or other active files cannot execute as static pages.
        var folder = Path.Combine(environment.ContentRootPath, "App_Data", "TaskFiles");
        Directory.CreateDirectory(folder);
        var storedName = Guid.NewGuid().ToString("N");
        await using var stream = new FileStream(Path.Combine(folder, storedName), FileMode.CreateNew);
        await upload.CopyToAsync(stream);
        return storedName;
    }

    private void DeletePhysicalFile(string? storedName)
    {
        if (string.IsNullOrWhiteSpace(storedName)) return;
        var path = Path.Combine(environment.ContentRootPath, "App_Data", "TaskFiles", storedName);
        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
    }
}
