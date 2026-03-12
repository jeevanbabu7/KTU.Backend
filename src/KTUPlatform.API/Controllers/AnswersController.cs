using KTUPlatform.Application.Features.Answers.Commands.CreateAnswer;
using KTUPlatform.Application.Features.Answers.Commands.DeleteAnswer;
using KTUPlatform.Application.Features.Answers.Commands.UpdateAnswer;
using KTUPlatform.Application.Features.Answers.Commands.VoteAnswer;
using KTUPlatform.Application.Features.Answers.Queries.GetAnswerById;
using KTUPlatform.Application.Features.Answers.Queries.GetAnswersByQuestion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KTUPlatform.API.Controllers;

[Authorize]
public class AnswersController : BaseApiController
{
    /// <summary>
    /// Create a new answer
    /// </summary>
    /// <param name="command">Answer creation data</param>
    /// <returns>Created answer information</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> CreateAnswer([FromBody] CreateAnswerCommand command)
    {
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Get a specific answer by ID
    /// </summary>
    /// <param name="id">Answer ID</param>
    /// <returns>Answer information</returns>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetAnswerById(Guid id)
    {
        var query = new GetAnswerByIdQuery { AnswerId = id };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Update an existing answer (owner only)
    /// </summary>
    /// <param name="id">Answer ID</param>
    /// <param name="command">Answer update data</param>
    /// <returns>Updated answer information</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> UpdateAnswer(Guid id, [FromBody] UpdateAnswerCommand command)
    {
        command.AnswerId = id;
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Delete an answer (owner only)
    /// </summary>
    /// <param name="id">Answer ID</param>
    /// <returns>Deletion result</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteAnswer(Guid id)
    {
        var command = new DeleteAnswerCommand { AnswerId = id };
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Vote on an answer
    /// </summary>
    /// <param name="id">Answer ID</param>
    /// <param name="command">Vote data</param>
    /// <returns>Vote result</returns>
    [HttpPost("{id}/vote")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> VoteAnswer(Guid id, [FromBody] VoteAnswerCommand command)
    {
        command.AnswerId = id;
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Get all answers for a specific question
    /// </summary>
    /// <param name="questionId">Question ID</param>
    /// <returns>List of answers for the question</returns>
    [HttpGet("question/{questionId}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetAnswersByQuestion(Guid questionId)
    {
        var query = new GetAnswersByQuestionQuery { QuestionId = questionId };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }
}
