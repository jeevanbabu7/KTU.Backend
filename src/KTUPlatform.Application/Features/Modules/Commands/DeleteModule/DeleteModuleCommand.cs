using KTUPlatform.Application.Common.Models;
using MediatR;

namespace KTUPlatform.Application.Features.Modules.Commands.DeleteModule;

public class DeleteModuleCommand : IRequest<Result<bool>>
{
    public Guid Id { get; set; }
}
