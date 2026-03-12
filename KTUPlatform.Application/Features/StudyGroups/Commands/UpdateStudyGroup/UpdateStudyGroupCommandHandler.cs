using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.StudyGroups.DTOs;
using KTUPlatform.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.StudyGroups.Commands.UpdateStudyGroup;

public class UpdateStudyGroupCommandHandler : IRequestHandler<UpdateStudyGroupCommand, Result<StudyGroupDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public UpdateStudyGroupCommandHandler(
        IApplicationDbContext context,
        IMapper mapper,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Result<StudyGroupDto>> Handle(UpdateStudyGroupCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Find study group
            var studyGroup = await _context.StudyGroups
                .Include(sg => sg.Creator)
                .Include(sg => sg.Subject)
                .Include(sg => sg.Members)
                    .ThenInclude(m => m.User)
                .FirstOrDefaultAsync(sg => sg.Id == request.GroupId && !sg.IsDeleted, cancellationToken);

            if (studyGroup == null)
            {
                throw new NotFoundException("Study Group", request.GroupId);
            }

            // Check if current user is the creator
            if (studyGroup.CreatorId != _currentUserService.UserId)
            {
                return Result<StudyGroupDto>.Failure("Only the creator can update the study group.");
            }

            // Update properties
            studyGroup.Name = request.Name;
            studyGroup.Description = request.Description;
            studyGroup.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var studyGroupDto = _mapper.Map<StudyGroupDto>(studyGroup);
            return Result<StudyGroupDto>.Success(studyGroupDto);
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result<StudyGroupDto>.Failure($"Failed to update study group: {ex.Message}");
        }
    }
}
