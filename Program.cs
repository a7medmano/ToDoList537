using Microsoft.EntityFrameworkCore;
using ToDoList537.Data;
using ToDoList537.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseStatusCodePagesWithReExecute("/Home/NotFoundPage");
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Tasks.Any())
    {
        var now = DateTime.Now;
        db.Tasks.AddRange(
            new TaskItem { Title = "Overdue task", Description = "This task is already overdue.", Deadline = now.AddHours(-30) },
            new TaskItem { Title = "Urgent task", Description = "Due within the next 24 hours.", Deadline = now.AddHours(8) },
            new TaskItem { Title = "Prepare report", Description = "Review and complete the report.", Deadline = now.AddHours(20) },
            new TaskItem { Title = "Plan weekly goals", Description = "Organize next week's priorities.", Deadline = now.AddDays(3) },
            new TaskItem { Title = "Review project", Description = "Check the current project progress.", Deadline = now.AddDays(6) },
            new TaskItem { Title = "Update documentation", Description = "Keep project notes up to date.", Deadline = now.AddDays(12) },
            new TaskItem { Title = "Long-term task", Description = "A task with a later deadline.", Deadline = now.AddDays(21) }
        );
        db.SaveChanges();
    }
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
