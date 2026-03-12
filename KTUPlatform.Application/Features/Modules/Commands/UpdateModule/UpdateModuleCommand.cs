using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Modules.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Modules.Commands.UpdateModule;

public class UpdateModuleCommand : IRequest<Result<ModuleDto>>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? OrderIndex { get; set; }
}
