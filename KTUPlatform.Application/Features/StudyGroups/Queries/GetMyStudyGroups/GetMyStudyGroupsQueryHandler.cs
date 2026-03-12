using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.StudyGroups.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.StudyGroups.Queries.GetMyStudyGroups;

public class GetMyStudyGroupsQueryHandler : IRequestHandler<GetMyStudyGroupsQuery, Result<List<StudyGroupDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public GetMyStudyGroupsQueryHandler(
        IApplicationDbContext context,
        IMapper mapper,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<StudyGroupDto>>> Handle(GetMyStudyGroupsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Get all study groups where current user is an active member
            var studyGroupIds = await _context.StudyGroupMembers
                .Where(m => m.UserId == _currentUserService.UserId && m.IsActive)
                .Select(m => m.StudyGroupId)
                .ToListAsync(cancellationToken);

            var studyGroups = await _context.StudyGroups
                .Include(sg => sg.Creator)
                .Include(sg => sg.Subject)
                .Include(sg => sg.Members.Where(m => m.IsActive))
                    .ThenInclude(m => m.User)
                .Where(sg => studyGroupIds.Contains(sg.Id) && !sg.IsDeleted)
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
