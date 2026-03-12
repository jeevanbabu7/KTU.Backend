using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Modules.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Modules.Queries.GetModuleById;

public class GetModuleByIdQuery : IRequest<Result<ModuleDto>>
{
    public Guid Id { get; set; }
}
