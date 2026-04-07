using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Browse.Queries.GetBranches;

public class GetBranchesQueryHandler : IRequestHandler<GetBranchesQuery, Result<List<BranchDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetBranchesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<BranchDto>>> Handle(GetBranchesQuery request, CancellationToken cancellationToken)
    {
        var branches = await _context.Subjects
            .Where(s => s.Branch != null && s.Branch != "Common")
            .GroupBy(s => s.Branch)
            .Select(g => new BranchDto
            {
                Name = g.Key!,
                Code = GetBranchCode(g.Key!),
                SubjectCount = g.Count()
            })
            .OrderBy(b => b.Name)
            .ToListAsync(cancellationToken);

        return Result<List<BranchDto>>.Success(branches);
    }

    private static string GetBranchCode(string branchName)
    {
        return branchName switch
        {
            "Computer Science and Engineering" => "CSE",
            "Electronics and Communication Engineering" => "ECE",
            "Mechanical Engineering" => "ME",
            "Civil Engineering" => "CE",
            "Electrical and Electronics Engineering" => "EEE",
            _ => branchName
        };
    }
}
