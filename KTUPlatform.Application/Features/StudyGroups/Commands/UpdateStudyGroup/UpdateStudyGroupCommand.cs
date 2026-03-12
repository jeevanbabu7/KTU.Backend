using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.StudyGroups.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.StudyGroups.Commands.UpdateStudyGroup;

public class UpdateStudyGroupCommand : IRequest<Result<StudyGroupDto>>
{
    public Guid GroupId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
