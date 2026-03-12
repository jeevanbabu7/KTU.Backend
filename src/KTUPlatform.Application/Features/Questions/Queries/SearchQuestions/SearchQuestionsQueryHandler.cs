using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Questions.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Questions.Queries.SearchQuestions;

public class SearchQuestionsQueryHandler : IRequestHandler<SearchQuestionsQuery, Result<PaginatedList<QuestionDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public SearchQuestionsQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedList<QuestionDto>>> Handle(SearchQuestionsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var keyword = request.Keyword.ToLower().Trim();

            // Build the base query
            var query = _context.Questions
                .Include(q => q.User)
                .Include(q => q.Answers.Where(a => !a.IsDeleted))
                .Include(q => q.QuestionTags)
                    .ThenInclude(qt => qt.Tag)
                .Where(q => !q.IsDeleted);

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(q =>
                    q.Title.ToLower().Contains(keyword) ||
                    q.Content.ToLower().Contains(keyword));
            }

            // Get total count
            var totalCount = await query.CountAsync(cancellationToken);

            // Apply pagination
            var questions = await query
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
            return Result<PaginatedList<QuestionDto>>.Failure($"Failed to search questions: {ex.Message}");
        }
    }
}
