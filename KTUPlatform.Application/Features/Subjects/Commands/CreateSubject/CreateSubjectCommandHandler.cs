using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Subjects.DTOs;
using KTUPlatform.Domain.Entities;
using MediatR;

namespace KTUPlatform.Application.Features.Subjects.Commands.CreateSubject;

public class CreateSubjectCommandHandler : IRequestHandler<CreateSubjectCommand, Result<SubjectDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateSubjectCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<SubjectDto>> Handle(CreateSubjectCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var subject = new Subject
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description
            };

            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync(cancellationToken);

            var subjectDto = _mapper.Map<SubjectDto>(subject);

            return Result<SubjectDto>.Success(subjectDto);
        }
        catch (Exception ex)
        {
            return Result<SubjectDto>.Failure($"Failed to create subject: {ex.Message}");
        }
    }
}
