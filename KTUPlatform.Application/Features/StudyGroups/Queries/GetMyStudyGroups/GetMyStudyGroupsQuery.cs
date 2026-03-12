using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.StudyGroups.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.StudyGroups.Queries.GetMyStudyGroups;

public class GetMyStudyGroupsQuery : IRequest<Result<List<StudyGroupDto>>>
{
}
