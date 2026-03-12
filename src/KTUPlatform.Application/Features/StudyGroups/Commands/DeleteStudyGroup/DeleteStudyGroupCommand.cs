using KTUPlatform.Application.Common.Models;
using MediatR;

namespace KTUPlatform.Application.Features.StudyGroups.Commands.DeleteStudyGroup;

public class DeleteStudyGroupCommand : IRequest<Result<bool>>
{
    public Guid GroupId { get; set; }
}
