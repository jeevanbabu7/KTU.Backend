using KTUPlatform.Application.Features.Comments.Commands.CreateComment;
using KTUPlatform.Application.Features.Comments.Commands.DeleteComment;
using KTUPlatform.Application.Features.Comments.Commands.UpdateComment;
using KTUPlatform.Application.Features.Comments.Queries.GetCommentsByAnswer;
using KTUPlatform.Application.Features.Comments.Queries.GetCommentsByQuestion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KTUPlatform.API.Controllers;

[Authorize]
public class CommentsController : BaseApiController
{
    /// <summary>
    /// Create a new comment on a question or answer
    /// </summary>
    /// <param name="command">Comment creation data</param>
    /// <returns>Created comment information</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> CreateComment([FromBody] CreateCommentCommand command)
    {
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Update an existing comment (owner only)
    /// </summary>
    /// <param name="id">Comment ID</param>
    /// <param name="command">Comment update data</param>
    /// <returns>Updated comment information</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> UpdateComment(Guid id, [FromBody] UpdateCommentCommand command)
    {
        command.CommentId = id;
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Delete a comment (owner only)
    /// </summary>
    /// <param name="id">Comment ID</param>
    /// <returns>Deletion result</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteComment(Guid id)
    {
        var command = new DeleteCommentCommand { CommentId = id };
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Get all comments for a specific question
    /// </summary>
    /// <param name="questionId">Question ID</param>
    /// <returns>List of comments with nested replies</returns>
    [HttpGet("question/{questionId}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetCommentsByQuestion(Guid questionId)
    {
        var query = new GetCommentsByQuestionQuery { QuestionId = questionId };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Get all comments for a specific answer
    /// </summary>
    /// <param name="answerId">Answer ID</param>
    /// <returns>List of comments with nested replies</returns>
    [HttpGet("answer/{answerId}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetCommentsByAnswer(Guid answerId)
    {
        var query = new GetCommentsByAnswerQuery { AnswerId = answerId };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }
}
