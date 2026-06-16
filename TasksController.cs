using Microsoft.AspNetCore.Mvc;

using ToDoList.Data;
using ToDoList.Models;

namespace ToDoList.Controllers
{
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;
        public TasksController(ApplicationDbContext context) {
            _context = context;
        }
public IActionResult Create()
{
    return View();
}
[HttpPost]
public IActionResult Create(TaskItem task)
{
    int? userId = HttpContext.Session.GetInt32("UserId");

    if (userId == null)
        return RedirectToAction("Login", "Account");

    task.UserId = userId.Value;

task.Status ="Pending";
_context.Tasks.Add(task);

    _context.SaveChanges();

    return RedirectToAction("Index");
}


public IActionResult Index()
{
    int? userId = HttpContext.Session.GetInt32("UserId");
    string role = HttpContext.Session.GetString("Role") ?? "User";

    if (userId == null)
        return RedirectToAction("Login", "Account");

    List<TaskItem>
    tasks;

    if (role == "Admin")
    {
    tasks = _context.Tasks.ToList();
    }
    else
    {
    tasks = _context.Tasks.Where(t => t.UserId == userId).ToList();
    }

    return View(tasks);
    }
    public IActionResult Delete(int id)
    {
    int? userId = HttpContext.Session.GetInt32("UserId");
    string role = HttpContext.Session.GetString("Role") ?? "User";

    var task = _context.Tasks.Find(id);

    if (task == null)
    return NotFound();

    if (role != "Admin" && task.UserId != userId)
    return Unauthorized();

    _context.Tasks.Remove(task);
    _context.SaveChanges();

    return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
    int? userId = HttpContext.Session.GetInt32("UserId");
    string role = HttpContext.Session.GetString("Role") ?? "User";

    var task = _context.Tasks.Find(id);

    if (task == null)
    return NotFound();

    if (role != "Admin" && task.UserId != userId)
    return Unauthorized();

    return View(task);
    }

    [HttpPost]
    public IActionResult Edit(TaskItem task)
    {
    int? userId = HttpContext.Session.GetInt32("UserId");
    string role = HttpContext.Session.GetString("Role") ?? "User";

    var existingTask = _context.Tasks.Find(task.TaskItemId);

    if (existingTask == null)
    return NotFound();

    if (role != "Admin" && existingTask.UserId != userId)
    return Unauthorized();

    existingTask.Title = task.Title;
    existingTask.Description = task.Description;
    existingTask.DueDate = task.DueDate;
    existingTask.Status = task.Status;

    _context.SaveChanges();

    return RedirectToAction("Index");
    }


    public IActionResult Details(int id)
    {
    int? userId = HttpContext.Session.GetInt32("UserId");
    string role = HttpContext.Session.GetString("Role") ?? "User";

    if (userId == null)
    return RedirectToAction("Login", "Account");

    var task = _context.Tasks.FirstOrDefault(x => x.TaskItemId == id);

    if (task == null)
    return NotFound();


    if (role != "Admin" && task.UserId != userId)
    return Unauthorized();

    return View(task);
    }
    public IActionResult Complete(int id)
    {
    int? userId = HttpContext.Session.GetInt32("UserId");
    string role = HttpContext.Session.GetString("Role") ?? "User";

    var task = _context.Tasks.Find(id);

    if (task == null)
    return NotFound();

    if (role != "Admin" && task.UserId != userId)
    return Unauthorized();

    task.Status = "Completed";
    _context.SaveChanges();

    return RedirectToAction("Index");
    }

    }
    }
