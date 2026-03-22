using Assignment_3.Models;

namespace Assignment_3.Data;

public static class UcmsSeed
{
    public static void EnsureSeeded(UcmsDbContext db)
    {
        // If there's already data, don't seed again.
        if (db.Courses.Any())
        {
            return;
        }

        // A few starter rows so the app has something to show on first run.
        var course1 = new Course { Code = "PROG8555", Title = "Microsoft Web Technologies", InstructorName = "Instructor A", Credits = 3 };
        var course2 = new Course { Code = "PROG8001", Title = "Software Quality", InstructorName = "Instructor B", Credits = 3 };
        var course3 = new Course { Code = "PROG8100", Title = "Cloud Fundamentals", InstructorName = "Instructor C", Credits = 3 };
        db.Courses.AddRange(course1, course2, course3);

        var student1 = new Student
        {
            FullName = "Student One",
            Email = "student.one@conestogac.on.ca",
        };
        db.Students.Add(student1);

        db.SaveChanges();

        // Add a starter registration so Delete can demonstrate exception handling.
        db.Registrations.Add(new Registration { CourseId = course1.Id, StudentId = student1.Id });
        db.SaveChanges();
    }
}
