using Microsoft.AspNetCore.Mvc;

namespace ToDoList537.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();

    [Route("Home/NotFoundPage")]
    public IActionResult NotFoundPage()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View();
    }
}
