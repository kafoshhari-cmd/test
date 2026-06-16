using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Data;
using ToDoList.Models;
using System.Linq;

namespace ToDoList.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
            public AccountController(ApplicationDbContext context)
        {
              _context = context;
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(User user)
        { if (ModelState.IsValid) {
                _context.Users.Add(user);
                _context.SaveChanges();
                return RedirectToAction("Login");

            } return View(user); }


        public IActionResult Login()
        { return View();
        }
        [HttpPost]
        public IActionResult Login(string email, string password) {

            var user = _context.Users.FirstOrDefault(
                x => x.Email == email && x.password == password
                );
            if (user != null)
            {
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("Role", user.Role);
                return RedirectToAction("Index", "Tasks");
            }
            ViewBag.Error = "Invalid login";
            return View();
        }
public IActionResult Users()
{
    string role = HttpContext.Session.GetString("Role");

    if (role != "Admin")
        return RedirectToAction("Index", "Tasks");

    var users = _context.Users.ToList();
    return View(users);
}
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}