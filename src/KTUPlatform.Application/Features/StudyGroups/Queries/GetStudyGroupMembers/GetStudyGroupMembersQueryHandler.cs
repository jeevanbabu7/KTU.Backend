using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.StudyGroups.DTOs;
using KTUPlatform.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.StudyGroups.Queries.GetStudyGroupMembers;

public class GetStudyGroupMembersQueryHandler : IRequestHandler<GetStudyGroupMembersQuery, Result<List<StudyGroupMemberDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetStudyGroupMembersQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<StudyGroupMemberDto>>> Handle(GetStudyGroupMembersQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Check if study group exists
            var studyGroupExists = await _context.StudyGroups
                .AnyAsync(sg => sg.Id == request.GroupId && !sg.IsDeleted, cancellationToken);

            if (!studyGroupExists)
            {
                throw new NotFoundException("Study Group", request.GroupId);
            }

            // Get all active members
            var members = await _context.StudyGroupMembers
                .Include(m => m.User)
                .Where(m => m.StudyGroupId == request.GroupId && m.IsActive)
                .OrderBy(m => m.JoinedAt)
                .ToListAsync(cancellationToken);

            var memberDtos = _mapper.Map<List<StudyGroupMemberDto>>(members);
            return Result<List<StudyGroupMemberDto>>.Success(memberDtos);
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result<List<StudyGroupMemberDto>>.Failure($"Failed to retrieve study group members: {ex.Message}");
        }
    }
}
