using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KTUPlatform.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public abstract class BaseApiController : ControllerBase
{
    private IMediator? _mediator;
    protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<IMediator>();

    protected ActionResult HandleResult<T>(Application.Common.Models.Result<T> result)
    {
        if (result.IsSuccess)
        {
            if (result.Data == null)
                return NotFound();

            return Ok(result.Data);
        }

        return BadRequest(new { error = result.Error });
    }
}
