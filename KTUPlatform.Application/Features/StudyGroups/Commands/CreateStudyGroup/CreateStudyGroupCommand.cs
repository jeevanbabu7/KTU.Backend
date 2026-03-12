using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.StudyGroups.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.StudyGroups.Commands.CreateStudyGroup;

public class CreateStudyGroupCommand : IRequest<Result<StudyGroupDto>>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid SubjectId { get; set; }
    public int MaxMembers { get; set; }
}
