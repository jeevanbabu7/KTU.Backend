using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.StudyGroups.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.StudyGroups.Queries.GetStudyGroupMembers;

public class GetStudyGroupMembersQuery : IRequest<Result<List<StudyGroupMemberDto>>>
{
    public Guid GroupId { get; set; }
}
