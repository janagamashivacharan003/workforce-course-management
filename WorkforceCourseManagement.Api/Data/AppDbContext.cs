using Microsoft.EntityFrameworkCore;
using WorkforceCourseManagement.Api.Models;

namespace WorkforceCourseManagement.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Title = "C# Advanced Patterns", Description = "Deep dive into design patterns in C#", Domain = "Engineering", DurationHours = 16 },
            new Course { Id = 2, Title = "SQL Server Performance Tuning", Description = "Query optimization and indexing strategies", Domain = "Database", DurationHours = 12 },
            new Course { Id = 3, Title = "ASP.NET Core Web API", Description = "Building REST APIs with .NET 8", Domain = "Engineering", DurationHours = 20 },
            new Course { Id = 4, Title = "Agile & Scrum Fundamentals", Description = "Scrum ceremonies, roles, and artifacts", Domain = "Process", DurationHours = 8 }
        );
    }
}