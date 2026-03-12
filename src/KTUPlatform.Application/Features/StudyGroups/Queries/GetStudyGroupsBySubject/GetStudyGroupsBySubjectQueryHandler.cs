using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.StudyGroups.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.StudyGroups.Queries.GetStudyGroupsBySubject;

public class GetStudyGroupsBySubjectQueryHandler : IRequestHandler<GetStudyGroupsBySubjectQuery, Result<List<StudyGroupDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetStudyGroupsBySubjectQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<StudyGroupDto>>> Handle(GetStudyGroupsBySubjectQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Get all active study groups for the subject
            var studyGroups = await _context.StudyGroups
                .Include(sg => sg.Creator)
                .Include(sg => sg.Subject)
                .Include(sg => sg.Members.Where(m => m.IsActive))
                    .ThenInclude(m => m.User)
                .Where(sg => sg.SubjectId == request.SubjectId && sg.IsActive && !sg.IsDeleted)
                .OrderByDescending(sg => sg.CreatedAt)
                .ToListAsync(cancellationToken);

            var studyGroupDtos = _mapper.Map<List<StudyGroupDto>>(studyGroups);
            return Result<List<StudyGroupDto>>.Success(studyGroupDtos);
        }
        catch (Exception ex)
        {
            return Result<List<StudyGroupDto>>.Failure($"Failed to retrieve study groups: {ex.Message}");
        }
    }
}
