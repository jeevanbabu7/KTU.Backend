using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Subjects.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Subjects.Queries.GetAllSubjects;

public class GetAllSubjectsQuery : IRequest<Result<List<SubjectDto>>>
{
}
