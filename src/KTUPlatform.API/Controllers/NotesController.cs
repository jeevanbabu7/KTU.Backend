using KTUPlatform.Application.Features.Notes.Commands.CreateNote;
using KTUPlatform.Application.Features.Notes.Commands.DeleteNote;
using KTUPlatform.Application.Features.Notes.Queries.GetNoteById;
using KTUPlatform.Application.Features.Notes.Queries.GetNotesByModule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KTUPlatform.API.Controllers;

[Authorize]
public class NotesController : BaseApiController
{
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
        var result = await Mediator.Send(command);
        return HandleResult(result);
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
    [HttpGet("{id}")]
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
    [HttpGet("{id}/download")]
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
    [HttpDelete("{id}")]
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
}
