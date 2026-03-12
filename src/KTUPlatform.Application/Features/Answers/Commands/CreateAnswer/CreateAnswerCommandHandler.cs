using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Answers.DTOs;
using KTUPlatform.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Answers.Commands.CreateAnswer;

public class CreateAnswerCommandHandler : IRequestHandler<CreateAnswerCommand, Result<AnswerDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public CreateAnswerCommandHandler(
        IApplicationDbContext context,
        IMapper mapper,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Result<AnswerDto>> Handle(CreateAnswerCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Verify that the question exists
            var questionExists = await _context.Questions
                .AnyAsync(q => q.Id == request.QuestionId && !q.IsDeleted, cancellationToken);

            if (!questionExists)
            {
                return Result<AnswerDto>.Failure("Question not found.");
            }

            // Create Answer entity
            var answer = new Answer
            {
                Id = Guid.NewGuid(),
                QuestionId = request.QuestionId,
                UserId = _currentUserService.UserId,
                Content = request.Content,
                IsAccepted = false,
                VoteCount = 0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            // Save to database
            _context.Answers.Add(answer);
            await _context.SaveChangesAsync(cancellationToken);

            // Reload with navigation properties
            var createdAnswer = await _context.Answers
                .Include(a => a.User)
                .Include(a => a.Votes)
                .FirstOrDefaultAsync(a => a.Id == answer.Id, cancellationToken);

            // Map to AnswerDto and return
            var answerDto = _mapper.Map<AnswerDto>(createdAnswer);
            return Result<AnswerDto>.Success(answerDto);
        }
        catch (Exception ex)
        {
            return Result<AnswerDto>.Failure($"Failed to create answer: {ex.Message}");
        }
    }
}
