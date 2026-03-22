using Assignment_3.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment_3.Data;

// EF Core DbContext = the "bridge" between our C# classes and the SQLite database.
public sealed class UcmsDbContext : DbContext
{
    public UcmsDbContext(DbContextOptions<UcmsDbContext> options) : base(options)
    {
    }

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Keep course codes unique (e.g., only one "PROG8555").
        modelBuilder.Entity<Course>()
            .HasIndex(c => c.Code)
            .IsUnique();

        // Prevent duplicate registrations for the same student + course pair.
        modelBuilder.Entity<Registration>()
            .HasIndex(r => new { r.StudentId, r.CourseId })
            .IsUnique();
    }
}
