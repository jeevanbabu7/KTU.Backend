using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Tags.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Tags.Commands.CreateTag;

public class CreateTagCommand : IRequest<Result<TagDto>>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
