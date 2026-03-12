using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Subjects.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Subjects.Queries.GetSubjectById;

public class GetSubjectByIdQuery : IRequest<Result<SubjectDto>>
{
    public Guid Id { get; set; }
}
