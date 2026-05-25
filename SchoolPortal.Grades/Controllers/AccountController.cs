using Microsoft.AspNetCore.Mvc;
using SchoolPortal.Grades.ViewModels;

namespace SchoolPortal.Grades.Controllers;
public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Fake Login
        if (model.Email == "admin@test.com" &&
            model.Password == "123456")
        {
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError("", "Invalid Email or Password");

        return View(model);
    }
}
