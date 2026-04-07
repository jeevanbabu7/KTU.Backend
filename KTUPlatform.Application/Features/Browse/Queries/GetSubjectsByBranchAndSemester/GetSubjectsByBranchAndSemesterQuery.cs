using KTUPlatform.Application.Common.Models;
using MediatR;

namespace KTUPlatform.Application.Features.Browse.Queries.GetSubjectsByBranchAndSemester;

public record GetSubjectsByBranchAndSemesterQuery(string Branch, int Semester) : IRequest<Result<List<SubjectSummaryDto>>>;
