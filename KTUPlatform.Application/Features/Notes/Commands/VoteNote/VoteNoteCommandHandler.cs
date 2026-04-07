using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Notes.Commands.VoteNote;

public class VoteNoteCommandHandler : IRequestHandler<VoteNoteCommand, Result<Unit>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public VoteNoteCommandHandler(
        IApplicationDbContext _context,
        ICurrentUserService currentUserService)
    {
        this._context = _context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Unit>> Handle(VoteNoteCommand request, CancellationToken cancellationToken)
    {
        var note = await _context.Notes
            .FirstOrDefaultAsync(n => n.Id == request.NoteId, cancellationToken);

        if (note == null)
        {
            return Result<Unit>.Failure("Note not found");
        }

        var userId = _currentUserService.UserId;

        // Check if user already voted on this note
        var existingVote = await _context.Votes
            .FirstOrDefaultAsync(v => v.NoteId == request.NoteId && v.UserId == userId, cancellationToken);

        if (existingVote != null)
        {
            // If same vote type, remove the vote (toggle off)
            if (existingVote.Type == request.VoteType)
            {
                _context.Votes.Remove(existingVote);

                // Update note upvote count
                if (request.VoteType == Domain.Enums.VoteType.Upvote)
                {
                    note.UpvoteCount = Math.Max(0, note.UpvoteCount - 1);
                }
            }
            else
            {
                // Change vote type
                var oldType = existingVote.Type;
                existingVote.Type = request.VoteType;

                // Update note upvote count
                if (oldType == Domain.Enums.VoteType.Upvote)
                {
                    note.UpvoteCount = Math.Max(0, note.UpvoteCount - 1);
                }
                else if (request.VoteType == Domain.Enums.VoteType.Upvote)
                {
                    note.UpvoteCount++;
                }
            }
        }
        else
        {
            // Create new vote
            var vote = new Vote
            {
                Id = Guid.NewGuid(),
                NoteId = request.NoteId,
                UserId = userId,
                Type = request.VoteType,
                CreatedAt = DateTime.UtcNow
            };

            _context.Votes.Add(vote);

            // Update note upvote count
            if (request.VoteType == Domain.Enums.VoteType.Upvote)
            {
                note.UpvoteCount++;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Unit>.Success(Unit.Value);
    }
}
