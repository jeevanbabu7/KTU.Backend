using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Questions.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Questions.Queries.GetQuestionsBySubject;

public class GetQuestionsBySubjectQueryHandler : IRequestHandler<GetQuestionsBySubjectQuery, Result<PaginatedList<QuestionDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetQuestionsBySubjectQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedList<QuestionDto>>> Handle(GetQuestionsBySubjectQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Get total count
            var totalCount = await _context.Questions
                .Where(q => q.SubjectId == request.SubjectId && !q.IsDeleted)
                .CountAsync(cancellationToken);

            // Query questions by SubjectId with pagination
            var questions = await _context.Questions
                .Include(q => q.User)
                .Include(q => q.Answers.Where(a => !a.IsDeleted))
                .Include(q => q.QuestionTags)
                    .ThenInclude(qt => qt.Tag)
                .Where(q => q.SubjectId == request.SubjectId && !q.IsDeleted)
                .OrderByDescending(q => q.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            // Map to QuestionDto list
            var questionDtos = _mapper.Map<List<QuestionDto>>(questions);

            // Create paginated list
            var paginatedList = PaginatedList<QuestionDto>.Create(
                questionDtos,
                totalCount,
                request.PageNumber,
                request.PageSize);

            return Result<PaginatedList<QuestionDto>>.Success(paginatedList);
        }
        catch (Exception ex)
        {
            return Result<PaginatedList<QuestionDto>>.Failure($"Failed to retrieve questions: {ex.Message}");
        }
    }
}
