using Assignment_3.Filters;
using Assignment_3.Data;
using Assignment_3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment_3.Controllers;

// Student-facing course pages: list courses, view details, register, etc.
// We apply ActivityLogFilter here (controller-level) to log course page activity.
[ServiceFilter(typeof(ActivityLogFilter))]
public class CourseController : Controller
{
    private readonly UcmsDbContext _db;
    public CourseController(UcmsDbContext db)
    {
        _db = db;
    }
    public IActionResult Index()
    {
        // Read-only query: AsNoTracking is a tiny perf win for pages that don't edit data.
        var courses = _db.Courses.AsNoTracking().OrderBy(c => c.Code).ToList();
        return View(courses);
    }
    public IActionResult Details(int id)
    {
        // Look up the course by primary key.
        var course = _db.Courses.AsNoTracking().FirstOrDefault(c => c.Id == id);
        if (course is null)
        {
            return NotFound();
        }

        // Beginner-friendly shortcut: "current student" = the first student row we seeded.
        var studentId = _db.Students.OrderBy(s => s.Id).Select(s => s.Id).FirstOrDefault();
        ViewData["RegisteredCount"] = _db.Registrations.Count(r => r.CourseId == id);
        ViewData["IsRegistered"] = studentId != 0 && _db.Registrations.Any(r => r.CourseId == id && r.StudentId == studentId);
        return View(course);
    }

    // Used to demonstrate the GlobalExceptionFilter:
    // if students are registered, we throw and the filter redirects to /Home/Error.
    public IActionResult Delete(int id)
    {
        var registeredCount = _db.Registrations.Count(r => r.CourseId == id);
        if (registeredCount > 0)
        {
            throw new InvalidOperationException("Cannot delete a course that still has registered students.");
        }

        var course = _db.Courses.FirstOrDefault(c => c.Id == id);
        if (course is not null)
        {
            _db.Courses.Remove(course);
            _db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }
}
