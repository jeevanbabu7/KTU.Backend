using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.API.Controllers;

[Authorize]
public class ModulesController : BaseApiController
{
    private readonly IApplicationDbContext _context;

    public ModulesController(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all modules for a subject
    /// </summary>
    [HttpGet("subject/{subjectId}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> GetModulesBySubject(Guid subjectId)
    {
        var modules = await _context.Modules
            .Where(m => m.SubjectId == subjectId && !m.IsDeleted)
            .OrderBy(m => m.OrderIndex)
            .Select(m => new
            {
                m.Id,
                m.Name,
                m.Description,
                m.OrderIndex,
                m.SubjectId,
                m.CreatedAt,
                NotesCount = m.Notes.Count(n => !n.IsDeleted),
                QuestionsCount = m.Questions.Count(q => !q.IsDeleted)
            })
            .ToListAsync();

        return Ok(modules);
    }

    /// <summary>
    /// Get a specific module by ID
    /// </summary>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetModuleById(Guid id)
    {
        var module = await _context.Modules
            .Include(m => m.Subject)
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

        if (module == null)
        {
            return NotFound(new { error = "Module not found" });
        }

        return Ok(new
        {
            module.Id,
            module.Name,
            module.Description,
            module.OrderIndex,
            module.SubjectId,
            Subject = new
            {
                module.Subject.Id,
                module.Subject.Name,
                module.Subject.Code
            },
            module.CreatedAt
        });
    }

    /// <summary>
    /// Create a new module (Admin only)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> CreateModule([FromBody] CreateModuleRequest request)
    {
        var subject = await _context.Subjects.FindAsync(request.SubjectId);
        if (subject == null || subject.IsDeleted)
        {
            return BadRequest(new { error = "Subject not found" });
        }

        var module = new Module
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            OrderIndex = request.OrderIndex,
            SubjectId = request.SubjectId
        };

        _context.Modules.Add(module);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetModuleById), new { id = module.Id }, new
        {
            module.Id,
            module.Name,
            module.Description,
            module.OrderIndex,
            module.SubjectId
        });
    }

    /// <summary>
    /// Update a module (Admin only)
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> UpdateModule(Guid id, [FromBody] UpdateModuleRequest request)
    {
        var module = await _context.Modules.FindAsync(id);
        if (module == null || module.IsDeleted)
        {
            return NotFound(new { error = "Module not found" });
        }

        module.Name = request.Name;
        module.Description = request.Description;
        module.OrderIndex = request.OrderIndex;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            module.Id,
            module.Name,
            module.Description,
            module.OrderIndex,
            module.SubjectId
        });
    }

    /// <summary>
    /// Delete a module (Admin only)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteModule(Guid id)
    {
        var module = await _context.Modules.FindAsync(id);
        if (module == null || module.IsDeleted)
        {
            return NotFound(new { error = "Module not found" });
        }

        _context.Modules.Remove(module);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Module deleted successfully" });
    }
}

public class CreateModuleRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? OrderIndex { get; set; }
    public Guid SubjectId { get; set; }
}

public class UpdateModuleRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? OrderIndex { get; set; }
}
