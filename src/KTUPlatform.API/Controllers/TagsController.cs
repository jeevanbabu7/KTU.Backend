using KTUPlatform.Application.Features.Tags.Commands.CreateTag;
using KTUPlatform.Application.Features.Tags.Commands.DeleteTag;
using KTUPlatform.Application.Features.Tags.Queries.GetAllTags;
using KTUPlatform.Application.Features.Tags.Queries.GetPopularTags;
using KTUPlatform.Application.Features.Tags.Queries.GetQuestionsByTag;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KTUPlatform.API.Controllers;

[Authorize]
public class TagsController : BaseApiController
{
    /// <summary>
    /// Get all tags
    /// </summary>
    /// <returns>List of all tags ordered by usage count</returns>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetAllTags()
    {
        var query = new GetAllTagsQuery();
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Get popular tags
    /// </summary>
    /// <param name="limit">Number of tags to return (default: 20)</param>
    /// <returns>List of most popular tags</returns>
    [HttpGet("popular")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetPopularTags([FromQuery] int limit = 20)
    {
        var query = new GetPopularTagsQuery { Limit = limit };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Get questions by tag name
    /// </summary>
    /// <param name="tagName">Tag name</param>
    /// <returns>List of questions with the specified tag</returns>
    [HttpGet("{tagName}/questions")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetQuestionsByTag(string tagName)
    {
        var query = new GetQuestionsByTagQuery { TagName = tagName };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Create a new tag
    /// </summary>
    /// <param name="command">Tag creation data</param>
    /// <returns>Created tag information</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> CreateTag([FromBody] CreateTagCommand command)
    {
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Delete a tag (only if not in use)
    /// </summary>
    /// <param name="id">Tag ID</param>
    /// <returns>Deletion result</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteTag(Guid id)
    {
        var command = new DeleteTagCommand { TagId = id };
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }
}
