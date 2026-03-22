using Assignment_3.Data;
using Assignment_3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment_3.Controllers;

// Student pages: profile + registration.
public class StudentController : Controller
{
    private readonly UcmsDbContext _db;

    public StudentController(UcmsDbContext db)
    {
        _db = db;
    }

    public IActionResult Profile()
    {
        // Beginner-friendly shortcut: "current student" = the first student row.
        var student = _db.Students.AsNoTracking().OrderBy(s => s.Id).FirstOrDefault();
        if (student is null)
        {
            return NotFound();
        }

        return View(student);
    }

    public IActionResult Registration()
    {
        // Show all courses with a Register button.
        var courses = _db.Courses.AsNoTracking().OrderBy(c => c.Code).ToList();
        return View(courses);
    }

    [HttpPost]
    public IActionResult Register(int courseId)
    {
        // Find the "current student" (first student row).
        var studentId = _db.Students.OrderBy(s => s.Id).Select(s => s.Id).FirstOrDefault();
        if (studentId == 0)
        {
            return NotFound();
        }

        var courseExists = _db.Courses.Any(c => c.Id == courseId);
        if (!courseExists)
        {
            return NotFound();
        }

        var alreadyRegistered = _db.Registrations.Any(r => r.CourseId == courseId && r.StudentId == studentId);
        if (!alreadyRegistered)
        {
            // Create the registration row (StudentId + CourseId).
            _db.Registrations.Add(new Registration { CourseId = courseId, StudentId = studentId });
            _db.SaveChanges();
        }

        TempData["StatusMessage"] = alreadyRegistered ? "You are already registered." : "Registration successful.";
        return RedirectToAction("Details", "Course", new { id = courseId });
    }
}
