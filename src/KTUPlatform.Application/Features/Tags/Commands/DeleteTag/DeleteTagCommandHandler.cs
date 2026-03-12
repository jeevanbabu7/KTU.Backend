using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Tags.Commands.DeleteTag;

public class DeleteTagCommandHandler : IRequestHandler<DeleteTagCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;

    public DeleteTagCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(DeleteTagCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var tag = await _context.Tags
                .Include(t => t.QuestionTags)
                .FirstOrDefaultAsync(t => t.Id == request.TagId, cancellationToken);

            if (tag == null)
            {
                return Result<bool>.Failure("Tag not found");
            }

            // Check if tag is being used
            if (tag.QuestionTags.Any())
            {
                return Result<bool>.Failure("Cannot delete tag that is currently in use");
            }

            _context.Tags.Remove(tag);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Failed to delete tag: {ex.Message}");
        }
    }
}
