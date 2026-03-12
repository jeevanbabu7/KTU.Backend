using KTUPlatform.Application.Common.Models;
using MediatR;

namespace KTUPlatform.Application.Features.Subjects.Commands.DeleteSubject;

public class DeleteSubjectCommand : IRequest<Result<bool>>
{
    public Guid Id { get; set; }
}
