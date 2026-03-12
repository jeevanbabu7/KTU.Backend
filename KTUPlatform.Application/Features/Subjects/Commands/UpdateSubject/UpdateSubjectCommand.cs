using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Subjects.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Subjects.Commands.UpdateSubject;

public class UpdateSubjectCommand : IRequest<Result<SubjectDto>>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
