// ═══════════════════════════════════════════════════════════════
// Students Controller — MVC CRUD + JSON Endpoints
// ═══════════════════════════════════════════════════════════════
// Standard scaffolded CRUD (Index/Create/Edit/Delete/Details) for
// the Student entity. Also exposes GetAll() and GetById() returning
// raw JSON — consumed by the Grades microservice via HTTP.
// ═══════════════════════════════════════════════════════════════

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolPortal.Students.Data;
using SchoolPortal.Students.Models;

namespace SchoolPortal.Students.Controllers;

public class StudentsController(StudentsDbContext context) : Controller
{
    public async Task<ActionResult<List<Student>>> Index()
    {
        List<Student> students = await context.Students.AsNoTracking().ToListAsync();
        return View(students);
    }
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Student student)
    {
        if (ModelState.IsValid)
        {
            context.Add(student);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(student);
    }
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        Student? student = await context.Students.FindAsync(id);
        if (student == null) return NotFound();
        return View(student);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Student student)
    {
        if (id != student.Id) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                context.Update(student);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!context.Students.Any(s => s.Id == id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(student);
    }
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var student = await context.Students.FindAsync(id);
        if (student == null) return NotFound();
        return View(student);
    }
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await context.Students.FindAsync(id);
        if (student != null) context.Students.Remove(student);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<ActionResult<Student>> Details(int? id)
    {
        if (id == null) return NotFound();
        var student = await context.Students.FindAsync(id);
        if (student == null) return NotFound();
        return View(student);
    }
    // JSON endpoints consumed by Grades microservice
    public async Task<ActionResult<List<Student>>> GetAll()
    {
        var students = await  context.Students.AsNoTracking().ToListAsync();
        return Json(students);
    }
    public async Task<ActionResult<Student>> GetById(int? id)
    {
        if (id == null) return NotFound();
        var student = await context.Students.FindAsync(id);
        if (student == null) return NotFound();
        return Json(student);
    }
}