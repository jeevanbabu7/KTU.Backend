using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Subjects.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Subjects.Queries.GetSubjectById;

public class GetSubjectByIdQueryHandler : IRequestHandler<GetSubjectByIdQuery, Result<SubjectDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetSubjectByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<SubjectDto>> Handle(GetSubjectByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var subject = await _context.Subjects
                .Include(s => s.Modules)
                .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

            if (subject == null)
            {
                return Result<SubjectDto>.Failure("Subject not found");
            }

            var subjectDto = _mapper.Map<SubjectDto>(subject);

            return Result<SubjectDto>.Success(subjectDto);
        }
        catch (Exception ex)
        {
            return Result<SubjectDto>.Failure($"Failed to retrieve subject: {ex.Message}");
        }
    }
}
