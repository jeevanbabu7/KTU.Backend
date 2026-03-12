using KTUPlatform.Application.Features.QuestionPapers.Commands.CreateQuestionPaper;
using KTUPlatform.Application.Features.QuestionPapers.Commands.DeleteQuestionPaper;
using KTUPlatform.Application.Features.QuestionPapers.Queries.GetQuestionPaperById;
using KTUPlatform.Application.Features.QuestionPapers.Queries.GetQuestionPapersBySubject;
using KTUPlatform.Application.Features.QuestionPapers.Queries.GetQuestionPapersByYear;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KTUPlatform.API.Controllers;

[Authorize]
public class QuestionPapersController : BaseApiController
{
    /// <summary>
    /// Upload a new question paper
    /// </summary>
    /// <param name="command">Question paper upload data including file and metadata</param>
    /// <returns>Created question paper information</returns>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> UploadQuestionPaper([FromForm] CreateQuestionPaperCommand command)
    {
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Get a specific question paper by ID
    /// </summary>
    /// <param name="id">Question paper ID</param>
    /// <returns>Question paper information</returns>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetQuestionPaperById(Guid id)
    {
        var query = new GetQuestionPaperByIdQuery { QuestionPaperId = id };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Delete a question paper (owner or moderator only)
    /// </summary>
    /// <param name="id">Question paper ID</param>
    /// <returns>Deletion result</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteQuestionPaper(Guid id)
    {
        var command = new DeleteQuestionPaperCommand { QuestionPaperId = id };
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Get question papers by subject with optional filters
    /// </summary>
    /// <param name="subjectId">Subject ID</param>
    /// <param name="year">Optional year filter</param>
    /// <param name="examType">Optional exam type filter</param>
    /// <returns>List of question papers for the subject</returns>
    [HttpGet("subject/{subjectId}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetQuestionPapersBySubject(
        Guid subjectId,
        [FromQuery] int? year,
        [FromQuery] string? examType)
    {
        var query = new GetQuestionPapersBySubjectQuery
        {
            SubjectId = subjectId,
            Year = year,
            ExamType = examType
        };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Get question papers by year
    /// </summary>
    /// <param name="year">Year</param>
    /// <returns>List of question papers for the year</returns>
    [HttpGet("year/{year}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetQuestionPapersByYear(int year)
    {
        var query = new GetQuestionPapersByYearQuery { Year = year };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Get download URL for a question paper and increment download count
    /// </summary>
    /// <param name="id">Question paper ID</param>
    /// <returns>Download URL information</returns>
    [HttpGet("{id}/download")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetDownloadUrl(Guid id)
    {
        // Get the question paper information
        var query = new GetQuestionPaperByIdQuery { QuestionPaperId = id };
        var result = await Mediator.Send(query);

        if (!result.IsSuccess)
        {
            return HandleResult(result);
        }

        // TODO: Implement download count increment command
        // await Mediator.Send(new IncrementDownloadCountCommand { QuestionPaperId = id });

        // Return the download URL from the question paper data
        return Ok(new
        {
            downloadUrl = result.Data.FileUrl,
            fileName = result.Data.FileName,
            fileSize = result.Data.FileSize,
            fileType = result.Data.FileType
        });
    }
}
