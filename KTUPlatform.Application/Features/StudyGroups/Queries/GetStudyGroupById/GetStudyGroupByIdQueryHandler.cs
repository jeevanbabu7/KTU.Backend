using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.StudyGroups.DTOs;
using KTUPlatform.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.StudyGroups.Queries.GetStudyGroupById;

public class GetStudyGroupByIdQueryHandler : IRequestHandler<GetStudyGroupByIdQuery, Result<StudyGroupDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetStudyGroupByIdQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<StudyGroupDto>> Handle(GetStudyGroupByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Find study group with all related data
            var studyGroup = await _context.StudyGroups
                .Include(sg => sg.Creator)
                .Include(sg => sg.Subject)
                .Include(sg => sg.Members.Where(m => m.IsActive))
                    .ThenInclude(m => m.User)
                .FirstOrDefaultAsync(sg => sg.Id == request.GroupId && !sg.IsDeleted, cancellationToken);

            if (studyGroup == null)
            {
                throw new NotFoundException("Study Group", request.GroupId);
            }

            var studyGroupDto = _mapper.Map<StudyGroupDto>(studyGroup);
            return Result<StudyGroupDto>.Success(studyGroupDto);
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result<StudyGroupDto>.Failure($"Failed to retrieve study group: {ex.Message}");
        }
    }
}
