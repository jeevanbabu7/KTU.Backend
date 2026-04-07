using KTUPlatform.Application.Common.Models;
using MediatR;

namespace KTUPlatform.Application.Features.Browse.Queries.GetBranches;

public class GetBranchesQuery : IRequest<Result<List<BranchDto>>>
{
}
