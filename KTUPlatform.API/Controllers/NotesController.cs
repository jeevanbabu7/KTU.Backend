using KTUPlatform.Application.Features.Notes.Commands.CreateNote;
using KTUPlatform.Application.Features.Notes.Commands.DeleteNote;
using KTUPlatform.Application.Features.Notes.Commands.VoteNote;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Features.Notes.Queries.GetNoteById;
using KTUPlatform.Application.Features.Notes.Queries.GetAllNotes;
using KTUPlatform.Application.Features.Notes.Queries.GetNotesByModule;
using KTUPlatform.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.API.Controllers;

[Authorize]
public class NotesController : BaseApiController
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<NotesController> _logger;

    public NotesController(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        ILogger<NotesController> logger)
    {
        _context = context;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    /// <summary>
    /// Get all notes with optional filters
    /// </summary>
    /// <param name="subjectId">Optional subject filter</param>
    /// <param name="moduleId">Optional module filter</param>
    /// <param name="fileType">Optional file type filter</param>
    /// <param name="search">Optional text search for title/description</param>
    /// <param name="sortBy">Sort option: newest, oldest, mostDownloaded, title</param>
    /// <returns>List of notes</returns>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetAllNotes(
        [FromQuery] Guid? subjectId,
        [FromQuery] Guid? moduleId,
        [FromQuery] string? fileType,
        [FromQuery] string? search,
        [FromQuery] string? sortBy)
    {
        var query = new GetAllNotesQuery
        {
            SubjectId = subjectId,
            ModuleId = moduleId,
            FileType = fileType,
            Search = search,
            SortBy = sortBy
        };

        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Upload a new note
    /// </summary>
    /// <param name="command">Note upload data including file and metadata</param>
    /// <returns>Created note information</returns>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> UploadNote([FromForm] CreateNoteCommand command)
    {
        _logger.LogInformation(
            "UploadNote request received. SubjectId={SubjectId}, ModuleId={ModuleId}, ModuleNumber={ModuleNumber}, FileName={FileName}",
            command.SubjectId,
            command.ModuleId,
            command.ModuleNumber,
            command.File?.FileName);

        var hasValidModuleId = command.ModuleId.HasValue && command.ModuleId.Value != Guid.Empty;
        var hasValidModuleNumber = command.ModuleNumber.HasValue && command.ModuleNumber.Value > 0;

        if (!hasValidModuleId && !hasValidModuleNumber)
        {
            _logger.LogWarning(
                "UploadNote rejected due to missing module mapping. SubjectId={SubjectId}, ModuleId={ModuleId}, ModuleNumber={ModuleNumber}",
                command.SubjectId,
                command.ModuleId,
                command.ModuleNumber);

            return BadRequest(new
            {
                error = "Module selection is required. API did not receive moduleId/moduleNumber from upload form."
            });
        }

        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Backfill module mapping for legacy notes with null ModuleId.
    /// </summary>
    /// <remarks>
    /// Use this for old notes created before module mapping was enforced.
    /// </remarks>
    [HttpPost("backfill-module")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> BackfillModuleMapping([FromBody] BackfillNoteModuleRequest request)
    {
        if (request.SubjectId == Guid.Empty)
        {
            return BadRequest(new { error = "subjectId is required." });
        }

        if (request.ModuleNumber <= 0)
        {
            return BadRequest(new { error = "moduleNumber must be greater than 0." });
        }

        if (!_currentUserService.IsAuthenticated)
        {
            return Unauthorized();
        }

        if (!request.OnlyCurrentUser && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        var module = await _context.Modules
            .FirstOrDefaultAsync(m =>
                m.SubjectId == request.SubjectId &&
                !m.IsDeleted &&
                m.OrderIndex == request.ModuleNumber);

        if (module is null)
        {
            module = new Module
            {
                Id = Guid.NewGuid(),
                SubjectId = request.SubjectId,
                Name = $"Module {request.ModuleNumber}",
                Description = $"Auto-created by backfill for module {request.ModuleNumber}",
                OrderIndex = request.ModuleNumber,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            _context.Modules.Add(module);
        }

        var query = _context.Notes
            .Where(n => n.SubjectId == request.SubjectId && !n.IsDeleted && n.ModuleId == null);

        if (request.OnlyCurrentUser)
        {
            var currentUserId = _currentUserService.UserId;
            query = query.Where(n => n.UserId == currentUserId);
        }

        if (request.NoteIds is { Count: > 0 })
        {
            query = query.Where(n => request.NoteIds.Contains(n.Id));
        }

        var notesToUpdate = await query.ToListAsync();
        foreach (var note in notesToUpdate)
        {
            note.ModuleId = module.Id;
            note.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            updatedCount = notesToUpdate.Count,
            subjectId = request.SubjectId,
            moduleId = module.Id,
            moduleNumber = request.ModuleNumber,
            onlyCurrentUser = request.OnlyCurrentUser
        });
    }

    /// <summary>
    /// Get notes uploaded by the current authenticated user
    /// </summary>
    [HttpGet("my-notes")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> GetMyNotes()
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return Unauthorized();
        }

        var userId = _currentUserService.UserId;
        var notes = await _context.Notes
            .Include(n => n.Subject)
            .Include(n => n.Module)
            .Where(n => n.UserId == userId && !n.IsDeleted)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new
            {
                n.Id,
                n.Title,
                n.Description,
                n.SubjectId,
                SubjectName = n.Subject != null ? n.Subject.Name : null,
                n.ModuleId,
                ModuleNumber = n.Module != null ? n.Module.OrderIndex : null,
                n.FileId,
                n.FileName,
                n.FileUrl,
                n.FileSize,
                n.FileType,
                n.DownloadCount,
                n.UpvoteCount,
                n.CreatedAt,
                n.UpdatedAt,
                n.UserId,
                UserName = n.User != null ? n.User.Name : null,
                UserEmail = n.User != null ? n.User.Email : null,
                UserVoteType = (string?)null
            })
            .ToListAsync();

        return Ok(notes);
    }

    /// <summary>
    /// Get note statistics for the current user
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> GetNoteStats()
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return Unauthorized();
        }

        var userId = _currentUserService.UserId;
        var myNotes = _context.Notes.Where(n => n.UserId == userId && !n.IsDeleted);

        var notesUploaded = await myNotes.CountAsync();
        var totalDownloads = await myNotes.SumAsync(n => (int?)n.DownloadCount) ?? 0;
        var totalNotes = await _context.Notes.CountAsync(n => !n.IsDeleted);

        return Ok(new
        {
            totalNotes,
            totalDownloads,
            notesUploaded,
            popularSubjects = Array.Empty<string>()
        });
    }

    /// <summary>
    /// Get all notes for a specific module
    /// </summary>
    /// <param name="moduleId">Module ID</param>
    /// <returns>List of notes for the module</returns>
    [HttpGet("module/{moduleId}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetNotesByModule(Guid moduleId)
    {
        var query = new GetNotesByModuleQuery { ModuleId = moduleId };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Get a specific note by ID
    /// </summary>
    /// <param name="id">Note ID</param>
    /// <returns>Note information</returns>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetNoteById(Guid id)
    {
        var query = new GetNoteByIdQuery { NoteId = id };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Get download URL for a note and increment download count
    /// </summary>
    /// <param name="id">Note ID</param>
    /// <returns>Download URL information</returns>
    [HttpGet("{id:guid}/download")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetDownloadUrl(Guid id)
    {
        // Get the note information
        var query = new GetNoteByIdQuery { NoteId = id };
        var result = await Mediator.Send(query);

        if (!result.IsSuccess)
        {
            return HandleResult(result);
        }

        // TODO: Implement download count increment command
        // await Mediator.Send(new IncrementDownloadCountCommand { NoteId = id });

        // Return the download URL from the note data
        return Ok(new
        {
            downloadUrl = result.Data.FileUrl,
            fileName = result.Data.FileName,
            fileSize = result.Data.FileSize,
            fileType = result.Data.FileType
        });
    }

    /// <summary>
    /// Delete a note (owner only)
    /// </summary>
    /// <param name="id">Note ID</param>
    /// <returns>Deletion result</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteNote(Guid id)
    {
        var command = new DeleteNoteCommand { NoteId = id };
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Vote on a note (upvote/downvote)
    /// </summary>
    /// <param name="id">Note ID</param>
    /// <param name="request">Vote data</param>
    /// <returns>Vote result</returns>
    [HttpPost("{id:guid}/vote")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> VoteNote(Guid id, [FromBody] VoteNoteRequest request)
    {
        var command = new VoteNoteCommand(id, request.VoteType);
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }
}

public class VoteNoteRequest
{
    public Domain.Enums.VoteType VoteType { get; set; }
}

public class BackfillNoteModuleRequest
{
    public Guid SubjectId { get; set; }
    public int ModuleNumber { get; set; }
    public List<Guid>? NoteIds { get; set; }
    public bool OnlyCurrentUser { get; set; } = true;
}
