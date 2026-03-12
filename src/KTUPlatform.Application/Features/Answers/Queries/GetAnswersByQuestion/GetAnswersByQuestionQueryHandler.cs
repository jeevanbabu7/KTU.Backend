using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Answers.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Answers.Queries.GetAnswersByQuestion;

public class GetAnswersByQuestionQueryHandler : IRequestHandler<GetAnswersByQuestionQuery, Result<List<AnswerDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetAnswersByQuestionQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<AnswerDto>>> Handle(GetAnswersByQuestionQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Get all answers for the question with User and Votes included
            var answers = await _context.Answers
                .Include(a => a.User)
                .Include(a => a.Votes)
                .Where(a => a.QuestionId == request.QuestionId && !a.IsDeleted)
                .OrderByDescending(a => a.IsAccepted)  // Accepted answers first
                .ThenByDescending(a => a.VoteCount)    // Then by vote count
                .ThenByDescending(a => a.CreatedAt)    // Then by creation date
                .ToListAsync(cancellationToken);

            // Map to AnswerDto list
            var answerDtos = _mapper.Map<List<AnswerDto>>(answers);

            return Result<List<AnswerDto>>.Success(answerDtos);
        }
        catch (Exception ex)
        {
            return Result<List<AnswerDto>>.Failure($"Failed to retrieve answers: {ex.Message}");
        }
    }
}
