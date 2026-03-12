using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.StudyGroups.Commands.DeleteStudyGroup;

public class DeleteStudyGroupCommandHandler : IRequestHandler<DeleteStudyGroupCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteStudyGroupCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<bool>> Handle(DeleteStudyGroupCommand request, CancellationToken cancellationToken)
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

            // Check if current user is the creator
            if (studyGroup.CreatorId != _currentUserService.UserId)
            {
                return Result<bool>.Failure("Only the creator can delete the study group.");
            }

            // Soft delete the study group
            studyGroup.IsDeleted = true;
            studyGroup.IsActive = false;
            studyGroup.UpdatedAt = DateTime.UtcNow;

            // Deactivate all members
            var members = await _context.StudyGroupMembers
                .Where(m => m.StudyGroupId == request.GroupId && m.IsActive)
                .ToListAsync(cancellationToken);

            foreach (var member in members)
            {
                member.IsActive = false;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Failed to delete study group: {ex.Message}");
        }
    }
}
