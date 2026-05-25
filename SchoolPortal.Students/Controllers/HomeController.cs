// ═══════════════════════════════════════════════════════════════
// Home Controller — Landing page, Privacy, Error pages
// ═══════════════════════════════════════════════════════════════
// Serves the portal home page (with student count), privacy policy,
// and a generic error page for unhandled exceptions.
// ═══════════════════════════════════════════════════════════════

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolPortal.Students.Data;
using SchoolPortal.Students.Models;
using System.Diagnostics;


namespace SchoolPortal.Students.Controllers;

public class HomeController(ILogger<HomeController> logger, StudentsDbContext context) : Controller
{
    private readonly ILogger<HomeController> _logger = logger;
    private readonly StudentsDbContext _context = context;

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalStudents = await _context.Students.CountAsync();
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}