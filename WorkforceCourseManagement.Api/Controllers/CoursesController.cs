using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkforceCourseManagement.Api.Data;
using WorkforceCourseManagement.Api.Models;

namespace WorkforceCourseManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CoursesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? domain)
    {
        var query = _context.Courses.Where(c => c.IsActive);
        if (!string.IsNullOrEmpty(domain))
            query = query.Where(c => c.Domain == domain);
        return Ok(await query.ToListAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var course = await _context.Courses.Include(c => c.Enrollments).FirstOrDefaultAsync(c => c.Id == id);
        if (course is null) return NotFound();
        return Ok(course);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Course course)
    {
        _context.Courses.Add(course);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Course updated)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course is null) return NotFound();

        course.Title = updated.Title;
        course.Description = updated.Description;
        course.Domain = updated.Domain;
        course.DurationHours = updated.DurationHours;

        await _context.SaveChangesAsync();
        return NoContent();
    }
}