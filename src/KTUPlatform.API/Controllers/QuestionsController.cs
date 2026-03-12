using KTUPlatform.Application.Features.Questions.Commands.AcceptAnswer;
using KTUPlatform.Application.Features.Questions.Commands.CreateQuestion;
using KTUPlatform.Application.Features.Questions.Commands.DeleteQuestion;
using KTUPlatform.Application.Features.Questions.Commands.UpdateQuestion;
using KTUPlatform.Application.Features.Questions.Queries.GetQuestionById;
using KTUPlatform.Application.Features.Questions.Queries.GetQuestionsByModule;
using KTUPlatform.Application.Features.Questions.Queries.GetQuestionsBySubject;
using KTUPlatform.Application.Features.Questions.Queries.SearchQuestions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KTUPlatform.API.Controllers;

[Authorize]
public class QuestionsController : BaseApiController
{
    /// <summary>
    /// Create a new question
    /// </summary>
    /// <param name="command">Question data including title, content, subject, module, and tags</param>
    /// <returns>Created question information</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> CreateQuestion([FromBody] CreateQuestionCommand command)
    {
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Get a specific question by ID
    /// </summary>
    /// <param name="id">Question ID</param>
    /// <returns>Question information with answers</returns>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetQuestionById(Guid id)
    {
        var query = new GetQuestionByIdQuery { QuestionId = id };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Update a question (owner only)
    /// </summary>
    /// <param name="id">Question ID</param>
    /// <param name="command">Updated question data</param>
    /// <returns>Updated question information</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> UpdateQuestion(Guid id, [FromBody] UpdateQuestionCommand command)
    {
        if (id != command.QuestionId)
        {
            return BadRequest(new { error = "Question ID in URL does not match request body" });
        }

        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Delete a question (owner only)
    /// </summary>
    /// <param name="id">Question ID</param>
    /// <returns>Deletion result</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteQuestion(Guid id)
    {
        var command = new DeleteQuestionCommand { QuestionId = id };
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Accept an answer for a question (owner only)
    /// </summary>
    /// <param name="id">Question ID</param>
    /// <param name="command">Answer acceptance data</param>
    /// <returns>Acceptance result</returns>
    [HttpPost("{id}/accept-answer")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> AcceptAnswer(Guid id, [FromBody] AcceptAnswerCommand command)
    {
        if (id != command.QuestionId)
        {
            return BadRequest(new { error = "Question ID in URL does not match request body" });
        }

        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Get all questions for a specific module with pagination
    /// </summary>
    /// <param name="moduleId">Module ID</param>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 10)</param>
    /// <returns>Paginated list of questions for the module</returns>
    [HttpGet("module/{moduleId}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetQuestionsByModule(
        Guid moduleId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = new GetQuestionsByModuleQuery
        {
            ModuleId = moduleId,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Get all questions for a specific subject with pagination
    /// </summary>
    /// <param name="subjectId">Subject ID</param>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 10)</param>
    /// <returns>Paginated list of questions for the subject</returns>
    [HttpGet("subject/{subjectId}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetQuestionsBySubject(
        Guid subjectId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = new GetQuestionsBySubjectQuery
        {
            SubjectId = subjectId,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Search questions by keyword with pagination
    /// </summary>
    /// <param name="keyword">Search keyword</param>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 10)</param>
    /// <returns>Paginated list of matching questions</returns>
    [HttpGet("search")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> SearchQuestions(
        [FromQuery] string keyword,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = new SearchQuestionsQuery
        {
            Keyword = keyword ?? string.Empty,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }
}
