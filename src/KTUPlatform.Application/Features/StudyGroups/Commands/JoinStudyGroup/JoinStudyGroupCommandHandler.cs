using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Domain.Entities;
using KTUPlatform.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.StudyGroups.Commands.JoinStudyGroup;

public class JoinStudyGroupCommandHandler : IRequestHandler<JoinStudyGroupCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public JoinStudyGroupCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<bool>> Handle(JoinStudyGroupCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Find study group
            var studyGroup = await _context.StudyGroups
                .Include(sg => sg.Members)
                .FirstOrDefaultAsync(sg => sg.Id == request.GroupId && !sg.IsDeleted, cancellationToken);

            if (studyGroup == null)
            {
                throw new NotFoundException("Study Group", request.GroupId);
            }

            // Check if group is active
            if (!studyGroup.IsActive)
            {
                return Result<bool>.Failure("This study group is not active.");
            }

            // Check if user is already a member
            var existingMember = await _context.StudyGroupMembers
                .FirstOrDefaultAsync(m => m.StudyGroupId == request.GroupId
                    && m.UserId == _currentUserService.UserId
                    && m.IsActive, cancellationToken);

            if (existingMember != null)
            {
                return Result<bool>.Failure("You are already a member of this study group.");
            }

            // Check if group is full
            var activeMembersCount = studyGroup.Members.Count(m => m.IsActive);
            if (activeMembersCount >= studyGroup.MaxMembers)
            {
                return Result<bool>.Failure("This study group is full.");
            }

            // Add user as member
            var member = new StudyGroupMember
            {
                Id = Guid.NewGuid(),
                StudyGroupId = request.GroupId,
                UserId = _currentUserService.UserId,
                JoinedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.StudyGroupMembers.Add(member);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Failed to join study group: {ex.Message}");
        }
    }
}
