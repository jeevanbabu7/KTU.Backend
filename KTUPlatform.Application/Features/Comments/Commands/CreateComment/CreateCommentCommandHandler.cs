using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Comments.DTOs;
using KTUPlatform.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Comments.Commands.CreateComment;

public class CreateCommentCommandHandler : IRequestHandler<CreateCommentCommand, Result<CommentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public CreateCommentCommandHandler(
        IApplicationDbContext context,
        IMapper mapper,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Result<CommentDto>> Handle(CreateCommentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Validate that either QuestionId or AnswerId is provided (but not both)
            if (!request.QuestionId.HasValue && !request.AnswerId.HasValue)
            {
                return Result<CommentDto>.Failure("Either QuestionId or AnswerId must be provided");
            }

            if (request.QuestionId.HasValue && request.AnswerId.HasValue)
            {
                return Result<CommentDto>.Failure("Cannot comment on both Question and Answer simultaneously");
            }

            // Validate Question exists if QuestionId is provided
            if (request.QuestionId.HasValue)
            {
                var questionExists = await _context.Questions
                    .AnyAsync(q => q.Id == request.QuestionId.Value, cancellationToken);

                if (!questionExists)
                {
                    return Result<CommentDto>.Failure("Question not found");
                }
            }

            // Validate Answer exists if AnswerId is provided
            if (request.AnswerId.HasValue)
            {
                var answerExists = await _context.Answers
                    .AnyAsync(a => a.Id == request.AnswerId.Value, cancellationToken);

                if (!answerExists)
                {
                    return Result<CommentDto>.Failure("Answer not found");
                }
            }

            // Validate ParentComment exists if ParentCommentId is provided
            if (request.ParentCommentId.HasValue)
            {
                var parentExists = await _context.Comments
                    .AnyAsync(c => c.Id == request.ParentCommentId.Value, cancellationToken);

                if (!parentExists)
                {
                    return Result<CommentDto>.Failure("Parent comment not found");
                }
            }

            // Create new comment
            var comment = new Comment
            {
                Id = Guid.NewGuid(),
                Content = request.Content,
                UserId = _currentUserService.UserId,
                QuestionId = request.QuestionId,
                AnswerId = request.AnswerId,
                ParentCommentId = request.ParentCommentId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync(cancellationToken);

            // Fetch the comment with user details
            var createdComment = await _context.Comments
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == comment.Id, cancellationToken);

            var commentDto = _mapper.Map<CommentDto>(createdComment);
            return Result<CommentDto>.Success(commentDto);
        }
        catch (Exception ex)
        {
            return Result<CommentDto>.Failure($"Failed to create comment: {ex.Message}");
        }
    }
}
