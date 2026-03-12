using KTUPlatform.Application.Common.Models;
using MediatR;

namespace KTUPlatform.Application.Features.StudyGroups.Commands.JoinStudyGroup;

public class JoinStudyGroupCommand : IRequest<Result<bool>>
{
    public Guid GroupId { get; set; }
}
