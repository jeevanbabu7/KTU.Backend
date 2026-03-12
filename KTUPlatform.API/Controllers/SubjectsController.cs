using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.API.Controllers;

[Authorize]
public class SubjectsController : BaseApiController
{
    private readonly IApplicationDbContext _context;

    public SubjectsController(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all subjects
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> GetAllSubjects()
    {
        var subjects = await _context.Subjects
            .Where(s => !s.IsDeleted)
            .OrderBy(s => s.Name)
            .Select(s => new
            {
                s.Id,
                s.Name,
                s.Code,
                s.Description,
                s.Credits,
                s.Semester,
                s.CreatedAt,
                ModuleCount = s.Modules.Count(m => !m.IsDeleted)
            })
            .ToListAsync();

        return Ok(subjects);
    }

    /// <summary>
    /// Get a specific subject by ID
    /// </summary>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetSubjectById(Guid id)
    {
        var subject = await _context.Subjects
            .Include(s => s.Modules.Where(m => !m.IsDeleted))
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);

        if (subject == null)
        {
            return NotFound(new { error = "Subject not found" });
        }

        return Ok(new
        {
            subject.Id,
            subject.Name,
            subject.Code,
            subject.Description,
            subject.Credits,
            subject.Semester,
            subject.CreatedAt,
            Modules = subject.Modules.Select(m => new
            {
                m.Id,
                m.Name,
                m.Description,
                m.OrderIndex
            })
        });
    }

    /// <summary>
    /// Create a new subject (Admin only)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> CreateSubject([FromBody] CreateSubjectRequest request)
    {
        var existingSubject = await _context.Subjects
            .FirstOrDefaultAsync(s => s.Code == request.Code && !s.IsDeleted);

        if (existingSubject != null)
        {
            return BadRequest(new { error = "Subject with this code already exists" });
        }

        var subject = new Subject
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Code = request.Code,
            Description = request.Description,
            Credits = request.Credits,
            Semester = request.Semester
        };

        _context.Subjects.Add(subject);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetSubjectById), new { id = subject.Id }, new
        {
            subject.Id,
            subject.Name,
            subject.Code,
            subject.Description,
            subject.Credits,
            subject.Semester
        });
    }

    /// <summary>
    /// Update a subject (Admin only)
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> UpdateSubject(Guid id, [FromBody] UpdateSubjectRequest request)
    {
        var subject = await _context.Subjects.FindAsync(id);
        if (subject == null || subject.IsDeleted)
        {
            return NotFound(new { error = "Subject not found" });
        }

        subject.Name = request.Name;
        subject.Description = request.Description;
        subject.Credits = request.Credits;
        subject.Semester = request.Semester;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            subject.Id,
            subject.Name,
            subject.Code,
            subject.Description,
            subject.Credits,
            subject.Semester
        });
    }

    /// <summary>
    /// Delete a subject (Admin only)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteSubject(Guid id)
    {
        var subject = await _context.Subjects.FindAsync(id);
        if (subject == null || subject.IsDeleted)
        {
            return NotFound(new { error = "Subject not found" });
        }

        _context.Subjects.Remove(subject);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Subject deleted successfully" });
    }
}

public class CreateSubjectRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? Credits { get; set; }
    public int? Semester { get; set; }
}

public class UpdateSubjectRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? Credits { get; set; }
    public int? Semester { get; set; }
}
