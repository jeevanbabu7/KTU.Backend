using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Browse.Queries.GetSubjectsByBranchAndSemester;

public class GetSubjectsByBranchAndSemesterQueryHandler : IRequestHandler<GetSubjectsByBranchAndSemesterQuery, Result<List<SubjectSummaryDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetSubjectsByBranchAndSemesterQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<SubjectSummaryDto>>> Handle(GetSubjectsByBranchAndSemesterQuery request, CancellationToken cancellationToken)
    {
        var subjects = await _context.Subjects
            .Where(s => s.Branch == request.Branch && s.Semester == request.Semester)
            .Select(s => new SubjectSummaryDto
            {
                Id = s.Id,
                Name = s.Name,
                Code = s.Code,
                Description = s.Description,
                Credits = s.Credits,
                NotesCount = s.Notes.Count
            })
            .OrderBy(s => s.Code)
            .ToListAsync(cancellationToken);

        return Result<List<SubjectSummaryDto>>.Success(subjects);
    }
}
