using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.StudyGroups.DTOs;
using KTUPlatform.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.StudyGroups.Commands.CreateStudyGroup;

public class CreateStudyGroupCommandHandler : IRequestHandler<CreateStudyGroupCommand, Result<StudyGroupDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public CreateStudyGroupCommandHandler(
        IApplicationDbContext context,
        IMapper mapper,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Result<StudyGroupDto>> Handle(CreateStudyGroupCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Check if subject exists
            var subjectExists = await _context.Subjects
                .AnyAsync(s => s.Id == request.SubjectId && !s.IsDeleted, cancellationToken);

            if (!subjectExists)
            {
                return Result<StudyGroupDto>.Failure("Subject not found.");
            }

            // Create StudyGroup entity
            var studyGroup = new StudyGroup
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                SubjectId = request.SubjectId,
                MaxMembers = request.MaxMembers,
                CreatorId = _currentUserService.UserId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            // Add creator as first member
            var creatorMember = new StudyGroupMember
            {
                Id = Guid.NewGuid(),
                StudyGroupId = studyGroup.Id,
                UserId = _currentUserService.UserId,
                JoinedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.StudyGroups.Add(studyGroup);
            _context.StudyGroupMembers.Add(creatorMember);
            await _context.SaveChangesAsync(cancellationToken);

            // Load related data for DTO mapping
            var createdGroup = await _context.StudyGroups
                .Include(sg => sg.Creator)
                .Include(sg => sg.Subject)
                .Include(sg => sg.Members)
                    .ThenInclude(m => m.User)
                .FirstOrDefaultAsync(sg => sg.Id == studyGroup.Id, cancellationToken);

            var studyGroupDto = _mapper.Map<StudyGroupDto>(createdGroup);
            return Result<StudyGroupDto>.Success(studyGroupDto);
        }
        catch (Exception ex)
        {
            return Result<StudyGroupDto>.Failure($"Failed to create study group: {ex.Message}");
        }
    }
}
