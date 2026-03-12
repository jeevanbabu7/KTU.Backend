using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.QuestionPapers.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.QuestionPapers.Queries.GetQuestionPapersByYear;

public class GetQuestionPapersByYearQueryHandler : IRequestHandler<GetQuestionPapersByYearQuery, Result<List<QuestionPaperDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetQuestionPapersByYearQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<QuestionPaperDto>>> Handle(GetQuestionPapersByYearQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Query question papers by Year and include User and Subject navigation properties
            var questionPapers = await _context.QuestionPapers
                .Include(qp => qp.User)
                .Include(qp => qp.Subject)
                .Where(qp => qp.Year == request.Year && !qp.IsDeleted)
                .OrderByDescending(qp => qp.CreatedAt)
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
