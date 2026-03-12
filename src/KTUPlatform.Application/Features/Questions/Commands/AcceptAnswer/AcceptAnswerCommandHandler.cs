using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Questions.Commands.AcceptAnswer;

public class AcceptAnswerCommandHandler : IRequestHandler<AcceptAnswerCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public AcceptAnswerCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<bool>> Handle(AcceptAnswerCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Find the question
            var question = await _context.Questions
                .FirstOrDefaultAsync(q => q.Id == request.QuestionId && !q.IsDeleted, cancellationToken);

            if (question == null)
            {
                throw new NotFoundException("Question", request.QuestionId);
            }

            // Check if current user is the owner
            if (question.UserId != _currentUserService.UserId)
            {
                return Result<bool>.Failure("Only the question owner can accept an answer.");
            }

            // Find the answer
            var answer = await _context.Answers
                .FirstOrDefaultAsync(a => a.Id == request.AnswerId && a.QuestionId == request.QuestionId && !a.IsDeleted, cancellationToken);

            if (answer == null)
            {
                throw new NotFoundException("Answer", request.AnswerId);
            }

            // If there was a previously accepted answer, unmark it
            if (question.AcceptedAnswerId.HasValue)
            {
                var previousAnswer = await _context.Answers
                    .FirstOrDefaultAsync(a => a.Id == question.AcceptedAnswerId.Value, cancellationToken);

                if (previousAnswer != null)
                {
                    previousAnswer.IsAccepted = false;
                }
            }

            // Mark the new answer as accepted
            question.AcceptedAnswerId = request.AnswerId;
            question.UpdatedAt = DateTime.UtcNow;
            answer.IsAccepted = true;
            answer.UpdatedAt = DateTime.UtcNow;

            // Save changes
            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Failed to accept answer: {ex.Message}");
        }
    }
}
