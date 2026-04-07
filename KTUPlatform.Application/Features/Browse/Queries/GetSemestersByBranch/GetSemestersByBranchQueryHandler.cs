using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Browse.Queries.GetSemestersByBranch;

public class GetSemestersByBranchQueryHandler : IRequestHandler<GetSemestersByBranchQuery, Result<List<SemesterDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetSemestersByBranchQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<SemesterDto>>> Handle(GetSemestersByBranchQuery request, CancellationToken cancellationToken)
    {
        var semesters = await _context.Subjects
            .Where(s => s.Branch == request.Branch && s.Semester.HasValue)
            .GroupBy(s => s.Semester!.Value)
            .Select(g => new SemesterDto
            {
                Semester = g.Key,
                SubjectCount = g.Count()
            })
            .OrderBy(s => s.Semester)
            .ToListAsync(cancellationToken);

        return Result<List<SemesterDto>>.Success(semesters);
    }
}
