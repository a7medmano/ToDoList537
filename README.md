# ToDoList537

An ASP.NET Core MVC to-do list: a task list with add, edit, delete and complete, and a file kept for each task.

- Stack: C# on .NET 11 (`net11.0`), ASP.NET Core MVC, EF Core 11 on SQL Server
- Run: `dotnet run --project ToDoList537.csproj`, then open the URL it prints
- Database: SQL Server on `Server=.` with `Trusted_Connection=True`; the connection string is `DefaultConnection` in `appsettings.json`, so change the server name there if yours differs.
- Task files are written under `App_Data/TaskFiles`.

No test project.
