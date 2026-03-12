using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Subjects.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Subjects.Commands.UpdateSubject;

public class UpdateSubjectCommandHandler : IRequestHandler<UpdateSubjectCommand, Result<SubjectDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdateSubjectCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<SubjectDto>> Handle(UpdateSubjectCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var subject = await _context.Subjects
                .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

            if (subject == null)
            {
                return Result<SubjectDto>.Failure("Subject not found");
            }

            subject.Name = request.Name;
            subject.Description = request.Description;

            await _context.SaveChangesAsync(cancellationToken);

            var subjectDto = _mapper.Map<SubjectDto>(subject);

            return Result<SubjectDto>.Success(subjectDto);
        }
        catch (Exception ex)
        {
            return Result<SubjectDto>.Failure($"Failed to update subject: {ex.Message}");
        }
    }
}
