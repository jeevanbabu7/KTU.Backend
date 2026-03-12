using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Modules.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Modules.Commands.CreateModule;

public class CreateModuleCommand : IRequest<Result<ModuleDto>>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? OrderIndex { get; set; }
    public Guid SubjectId { get; set; }
}
