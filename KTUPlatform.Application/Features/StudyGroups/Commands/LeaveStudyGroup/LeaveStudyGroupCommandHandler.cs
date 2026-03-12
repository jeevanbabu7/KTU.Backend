using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.StudyGroups.Commands.LeaveStudyGroup;

public class LeaveStudyGroupCommandHandler : IRequestHandler<LeaveStudyGroupCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public LeaveStudyGroupCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<bool>> Handle(LeaveStudyGroupCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Find study group
            var studyGroup = await _context.StudyGroups
                .FirstOrDefaultAsync(sg => sg.Id == request.GroupId && !sg.IsDeleted, cancellationToken);

            if (studyGroup == null)
            {
                throw new NotFoundException("Study Group", request.GroupId);
            }

            // Check if user is the creator
            if (studyGroup.CreatorId == _currentUserService.UserId)
            {
                return Result<bool>.Failure("Creator cannot leave the study group. Please delete the group instead.");
            }

            // Find member record
            var member = await _context.StudyGroupMembers
                .FirstOrDefaultAsync(m => m.StudyGroupId == request.GroupId
                    && m.UserId == _currentUserService.UserId
                    && m.IsActive, cancellationToken);

            if (member == null)
            {
                return Result<bool>.Failure("You are not a member of this study group.");
            }

            // Mark member as inactive (soft delete)
            member.IsActive = false;
            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Failed to leave study group: {ex.Message}");
        }
    }
}
