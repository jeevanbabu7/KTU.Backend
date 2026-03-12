using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Answers.Commands.DeleteAnswer;

public class DeleteAnswerCommandHandler : IRequestHandler<DeleteAnswerCommand, Result<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteAnswerCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<string>> Handle(DeleteAnswerCommand request, CancellationToken cancellationToken)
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

            // Check if the current user is the owner
            if (answer.UserId != _currentUserService.UserId)
            {
                return Result<string>.Failure("You are not authorized to delete this answer.");
            }

            // Soft delete the answer
            answer.IsDeleted = true;
            answer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return Result<string>.Success("Answer deleted successfully.");
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"Failed to delete answer: {ex.Message}");
        }
    }
}
