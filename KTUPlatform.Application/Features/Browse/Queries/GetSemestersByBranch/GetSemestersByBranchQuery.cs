using KTUPlatform.Application.Common.Models;
using MediatR;

namespace KTUPlatform.Application.Features.Browse.Queries.GetSemestersByBranch;

public record GetSemestersByBranchQuery(string Branch) : IRequest<Result<List<SemesterDto>>>;
