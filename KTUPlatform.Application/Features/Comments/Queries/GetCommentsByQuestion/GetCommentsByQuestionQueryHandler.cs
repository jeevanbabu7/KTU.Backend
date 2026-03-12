using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Comments.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Comments.Queries.GetCommentsByQuestion;

public class GetCommentsByQuestionQueryHandler : IRequestHandler<GetCommentsByQuestionQuery, Result<List<CommentDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetCommentsByQuestionQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<CommentDto>>> Handle(GetCommentsByQuestionQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var comments = await _context.Comments
                .Include(c => c.User)
                .Include(c => c.Replies)
                    .ThenInclude(r => r.User)
                .Where(c => c.QuestionId == request.QuestionId && c.ParentCommentId == null)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync(cancellationToken);

            var commentDtos = _mapper.Map<List<CommentDto>>(comments);
            return Result<List<CommentDto>>.Success(commentDtos);
        }
        catch (Exception ex)
        {
            return Result<List<CommentDto>>.Failure($"Failed to retrieve comments: {ex.Message}");
        }
    }
}
