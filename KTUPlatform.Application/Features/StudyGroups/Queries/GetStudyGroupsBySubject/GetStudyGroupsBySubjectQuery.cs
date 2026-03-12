using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.StudyGroups.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.StudyGroups.Queries.GetStudyGroupsBySubject;

public class GetStudyGroupsBySubjectQuery : IRequest<Result<List<StudyGroupDto>>>
{
    public Guid SubjectId { get; set; }
}
