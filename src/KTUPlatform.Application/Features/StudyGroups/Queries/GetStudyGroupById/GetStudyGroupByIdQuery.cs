using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.StudyGroups.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.StudyGroups.Queries.GetStudyGroupById;

public class GetStudyGroupByIdQuery : IRequest<Result<StudyGroupDto>>
{
    public Guid GroupId { get; set; }
}
