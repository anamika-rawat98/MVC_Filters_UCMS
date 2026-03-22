namespace Assignment_3.Models;

// Join table: one row means "this student is registered in this course".
public sealed class Registration
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }
}
