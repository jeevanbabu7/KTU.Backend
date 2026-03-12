using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Questions.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Tags.Queries.GetQuestionsByTag;

public class GetQuestionsByTagQueryHandler : IRequestHandler<GetQuestionsByTagQuery, Result<List<QuestionDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetQuestionsByTagQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<QuestionDto>>> Handle(GetQuestionsByTagQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var questions = await _context.Questions
                .Include(q => q.User)
                .Include(q => q.Subject)
                .Include(q => q.Module)
                .Include(q => q.QuestionTags)
                    .ThenInclude(qt => qt.Tag)
                .Where(q => q.QuestionTags.Any(qt => qt.Tag.Name.ToLower() == request.TagName.ToLower()))
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync(cancellationToken);

            var questionDtos = _mapper.Map<List<QuestionDto>>(questions);
            return Result<List<QuestionDto>>.Success(questionDtos);
        }
        catch (Exception ex)
        {
            return Result<List<QuestionDto>>.Failure($"Failed to retrieve questions by tag: {ex.Message}");
        }
    }
}
