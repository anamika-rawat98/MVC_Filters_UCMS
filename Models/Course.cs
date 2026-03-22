namespace Assignment_3.Models;

// A simple course record stored in SQLite (EF Core).
public sealed class Course
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public string InstructorName { get; set; } = "";
    public int Credits { get; set; }
}
