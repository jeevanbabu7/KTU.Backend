using KTUPlatform.Application.Features.StudyGroups.Commands.CreateStudyGroup;
using KTUPlatform.Application.Features.StudyGroups.Commands.UpdateStudyGroup;
using KTUPlatform.Application.Features.StudyGroups.Commands.DeleteStudyGroup;
using KTUPlatform.Application.Features.StudyGroups.Commands.JoinStudyGroup;
using KTUPlatform.Application.Features.StudyGroups.Commands.LeaveStudyGroup;
using KTUPlatform.Application.Features.StudyGroups.Queries.GetStudyGroupById;
using KTUPlatform.Application.Features.StudyGroups.Queries.GetStudyGroupsBySubject;
using KTUPlatform.Application.Features.StudyGroups.Queries.GetMyStudyGroups;
using KTUPlatform.Application.Features.StudyGroups.Queries.GetStudyGroupMembers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KTUPlatform.API.Controllers;

[Authorize]
public class StudyGroupsController : BaseApiController
{
    /// <summary>
    /// Create a new study group
    /// </summary>
    /// <param name="command">Study group creation data</param>
    /// <returns>Created study group information</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> CreateStudyGroup([FromBody] CreateStudyGroupCommand command)
    {
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Get a specific study group by ID
    /// </summary>
    /// <param name="id">Study group ID</param>
    /// <returns>Study group information</returns>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetStudyGroupById(Guid id)
    {
        var query = new GetStudyGroupByIdQuery { GroupId = id };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Update a study group (creator only)
    /// </summary>
    /// <param name="id">Study group ID</param>
    /// <param name="command">Study group update data</param>
    /// <returns>Updated study group information</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> UpdateStudyGroup(Guid id, [FromBody] UpdateStudyGroupCommand command)
    {
        if (id != command.GroupId)
        {
            return BadRequest(new { error = "ID mismatch between route and body" });
        }

        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Delete a study group (creator only)
    /// </summary>
    /// <param name="id">Study group ID</param>
    /// <returns>Deletion result</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteStudyGroup(Guid id)
    {
        var command = new DeleteStudyGroupCommand { GroupId = id };
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Join a study group
    /// </summary>
    /// <param name="id">Study group ID</param>
    /// <returns>Join result</returns>
    [HttpPost("{id}/join")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> JoinStudyGroup(Guid id)
    {
        var command = new JoinStudyGroupCommand { GroupId = id };
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Leave a study group
    /// </summary>
    /// <param name="id">Study group ID</param>
    /// <returns>Leave result</returns>
    [HttpPost("{id}/leave")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> LeaveStudyGroup(Guid id)
    {
        var command = new LeaveStudyGroupCommand { GroupId = id };
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    /// <summary>
    /// Get all study groups for a specific subject
    /// </summary>
    /// <param name="subjectId">Subject ID</param>
    /// <returns>List of study groups for the subject</returns>
    [HttpGet("subject/{subjectId}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetStudyGroupsBySubject(Guid subjectId)
    {
        var query = new GetStudyGroupsBySubjectQuery { SubjectId = subjectId };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Get all study groups for the current authenticated user
    /// </summary>
    /// <returns>List of study groups the user is a member of or created</returns>
    [HttpGet("my-groups")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> GetCurrentUserStudyGroups()
    {
        var query = new GetMyStudyGroupsQuery();
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Get all members of a study group
    /// </summary>
    /// <param name="id">Study group ID</param>
    /// <returns>List of study group members</returns>
    [HttpGet("{id}/members")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetStudyGroupMembers(Guid id)
    {
        var query = new GetStudyGroupMembersQuery { GroupId = id };
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }
}
