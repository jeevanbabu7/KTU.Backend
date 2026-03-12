using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.QuestionPapers.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.QuestionPapers.Queries.GetQuestionPapersBySubject;

public class GetQuestionPapersBySubjectQueryHandler : IRequestHandler<GetQuestionPapersBySubjectQuery, Result<List<QuestionPaperDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetQuestionPapersBySubjectQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<QuestionPaperDto>>> Handle(GetQuestionPapersBySubjectQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Query question papers by SubjectId and include User and Subject navigation properties
            var query = _context.QuestionPapers
                .Include(qp => qp.User)
                .Include(qp => qp.Subject)
                .Where(qp => qp.SubjectId == request.SubjectId && !qp.IsDeleted);

            // Apply Year filter if provided
            if (request.Year.HasValue)
            {
                query = query.Where(qp => qp.Year == request.Year.Value);
            }

            // Apply ExamType filter if provided
            if (!string.IsNullOrWhiteSpace(request.ExamType))
            {
                query = query.Where(qp => qp.ExamType == request.ExamType);
            }

            // Order by Year descending, then by CreatedAt descending
            var questionPapers = await query
                .OrderByDescending(qp => qp.Year)
                .ThenByDescending(qp => qp.CreatedAt)
                .ToListAsync(cancellationToken);

            // Map to List<QuestionPaperDto>
            var questionPaperDtos = _mapper.Map<List<QuestionPaperDto>>(questionPapers);

            return Result<List<QuestionPaperDto>>.Success(questionPaperDtos);
        }
        catch (Exception ex)
        {
            return Result<List<QuestionPaperDto>>.Failure($"Failed to retrieve question papers: {ex.Message}");
        }
    }
}
