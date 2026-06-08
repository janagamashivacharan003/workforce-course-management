using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkforceCourseManagement.Api.Data;
using WorkforceCourseManagement.Api.Models;

namespace WorkforceCourseManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public EnrollmentsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Enroll([FromBody] Enrollment enrollment)
    {
        var courseExists = await _context.Courses.AnyAsync(c => c.Id == enrollment.CourseId && c.IsActive);
        if (!courseExists) return BadRequest("Course not found or inactive.");

        var alreadyEnrolled = await _context.Enrollments
            .AnyAsync(e => e.EmployeeId == enrollment.EmployeeId && e.CourseId == enrollment.CourseId);
        if (alreadyEnrolled) return Conflict("Employee is already enrolled in this course.");

        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetByEmployee), new { empId = enrollment.EmployeeId }, enrollment);
    }

    [HttpGet("employee/{empId}")]
    public async Task<IActionResult> GetByEmployee(int empId)
    {
        var enrollments = await _context.Enrollments
            .Include(e => e.Course)
            .Where(e => e.EmployeeId == empId)
            .ToListAsync();
        return Ok(enrollments);
    }

    [HttpPut("{id}/complete")]
    public async Task<IActionResult> MarkComplete(int id)
    {
        var enrollment = await _context.Enrollments.FindAsync(id);
        if (enrollment is null) return NotFound();

        enrollment.IsCompleted = true;
        enrollment.CompletedOn = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return NoContent();
    }
}