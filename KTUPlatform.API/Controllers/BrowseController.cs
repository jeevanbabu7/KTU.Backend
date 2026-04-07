using KTUPlatform.Application.Features.Browse.Queries.GetBranches;
using KTUPlatform.Application.Features.Browse.Queries.GetSemestersByBranch;
using KTUPlatform.Application.Features.Browse.Queries.GetSubjectsByBranchAndSemester;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KTUPlatform.API.Controllers;

[AllowAnonymous]
public class BrowseController : BaseApiController
{
    /// <summary>
    /// Get all available branches
    /// </summary>
    /// <returns>List of branches</returns>
    [HttpGet("branches")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> GetBranches()
    {
        var query = new GetBranchesQuery();
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Get all semesters for a specific branch
    /// </summary>
    /// <param name="branch">Branch name</param>
    /// <returns>List of semesters</returns>
    [HttpGet("branches/{branch}/semesters")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> GetSemestersByBranch(string branch)
    {
        var query = new GetSemestersByBranchQuery(Uri.UnescapeDataString(branch));
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    /// <summary>
    /// Get all subjects for a specific branch and semester
    /// </summary>
    /// <param name="branch">Branch name</param>
    /// <param name="semester">Semester number</param>
    /// <returns>List of subjects</returns>
    [HttpGet("branches/{branch}/semesters/{semester}/subjects")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> GetSubjectsByBranchAndSemester(string branch, int semester)
    {
        var query = new GetSubjectsByBranchAndSemesterQuery(
            Uri.UnescapeDataString(branch),
            semester
        );
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }
}
