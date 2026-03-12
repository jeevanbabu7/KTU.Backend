using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Domain.Entities;
using KTUPlatform.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Answers.Commands.VoteAnswer;

public class VoteAnswerCommandHandler : IRequestHandler<VoteAnswerCommand, Result<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public VoteAnswerCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<string>> Handle(VoteAnswerCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Find answer by ID
            var answer = await _context.Answers
                .FirstOrDefaultAsync(a => a.Id == request.AnswerId && !a.IsDeleted, cancellationToken);

            if (answer == null)
            {
                throw new NotFoundException("Answer", request.AnswerId);
            }

            // Check if user has already voted
            var existingVote = await _context.Votes
                .FirstOrDefaultAsync(v => v.AnswerId == request.AnswerId && v.UserId == _currentUserService.UserId, cancellationToken);

            if (existingVote != null)
            {
                // If same vote type, remove the vote (toggle)
                if (existingVote.Type == request.VoteType)
                {
                    _context.Votes.Remove(existingVote);
                    answer.VoteCount -= (int)existingVote.Type;
                    await _context.SaveChangesAsync(cancellationToken);
                    return Result<string>.Success("Vote removed successfully.");
                }

                // If different vote type, update the vote
                answer.VoteCount -= (int)existingVote.Type; // Remove old vote value
                existingVote.Type = request.VoteType;
                existingVote.CreatedAt = DateTime.UtcNow;
                answer.VoteCount += (int)request.VoteType; // Add new vote value
                await _context.SaveChangesAsync(cancellationToken);
                return Result<string>.Success("Vote updated successfully.");
            }

            // Create new vote
            var vote = new Vote
            {
                Id = Guid.NewGuid(),
                AnswerId = request.AnswerId,
                UserId = _currentUserService.UserId,
                Type = request.VoteType,
                CreatedAt = DateTime.UtcNow
            };

            _context.Votes.Add(vote);
            answer.VoteCount += (int)request.VoteType;
            await _context.SaveChangesAsync(cancellationToken);

            return Result<string>.Success("Vote added successfully.");
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"Failed to vote on answer: {ex.Message}");
        }
    }
}
