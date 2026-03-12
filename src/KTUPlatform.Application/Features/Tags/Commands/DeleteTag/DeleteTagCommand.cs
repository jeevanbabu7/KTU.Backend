using KTUPlatform.Application.Common.Models;
using MediatR;

namespace KTUPlatform.Application.Features.Tags.Commands.DeleteTag;

public class DeleteTagCommand : IRequest<Result<bool>>
{
    public Guid TagId { get; set; }
}
