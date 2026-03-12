using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Subjects.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Subjects.Queries.GetAllSubjects;

public class GetAllSubjectsQueryHandler : IRequestHandler<GetAllSubjectsQuery, Result<List<SubjectDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetAllSubjectsQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<SubjectDto>>> Handle(GetAllSubjectsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var subjects = await _context.Subjects
                .Include(s => s.Modules)
                .OrderBy(s => s.Name)
                .ToListAsync(cancellationToken);

            var subjectDtos = _mapper.Map<List<SubjectDto>>(subjects);

            return Result<List<SubjectDto>>.Success(subjectDtos);
        }
        catch (Exception ex)
        {
            return Result<List<SubjectDto>>.Failure($"Failed to retrieve subjects: {ex.Message}");
        }
    }
}
