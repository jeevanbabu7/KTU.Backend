using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Subjects.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Subjects.Commands.CreateSubject;

public class CreateSubjectCommand : IRequest<Result<SubjectDto>>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
