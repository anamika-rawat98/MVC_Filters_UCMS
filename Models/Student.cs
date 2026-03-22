namespace Assignment_3.Models;

// A simple student record stored in SQLite (EF Core).
public sealed class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
}
