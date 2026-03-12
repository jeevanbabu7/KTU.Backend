using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.QuestionPapers.Commands.DeleteQuestionPaper;

public class DeleteQuestionPaperCommandHandler : IRequestHandler<DeleteQuestionPaperCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly IAppwriteStorageService _storageService;
    private readonly ICurrentUserService _currentUserService;

    public DeleteQuestionPaperCommandHandler(
        IApplicationDbContext context,
        IAppwriteStorageService storageService,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _storageService = storageService;
        _currentUserService = currentUserService;
    }

    public async Task<Result<bool>> Handle(DeleteQuestionPaperCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Find question paper by ID
            var questionPaper = await _context.QuestionPapers
                .Include(qp => qp.User)
                .FirstOrDefaultAsync(qp => qp.Id == request.QuestionPaperId && !qp.IsDeleted, cancellationToken);

            if (questionPaper == null)
            {
                throw new NotFoundException("Question Paper", request.QuestionPaperId);
            }

            // Verify user owns the question paper or is a moderator
            // For now, we'll just check ownership. You can add role-based checks later
            if (questionPaper.UserId != _currentUserService.UserId)
            {
                return Result<bool>.Failure("You do not have permission to delete this question paper.");
            }

            // Delete file from Appwrite
            if (!string.IsNullOrEmpty(questionPaper.FileId))
            {
                var deleteResult = await _storageService.DeleteFileAsync(
                    questionPaper.FileId,
                    bucketId: "question-papers",
                    cancellationToken: cancellationToken);

                if (!deleteResult.IsSuccess)
                {
                    // Log the error but continue with soft delete
                    // You might want to implement proper logging here
                }
            }

            // Soft delete question paper
            questionPaper.IsDeleted = true;
            questionPaper.UpdatedAt = DateTime.UtcNow;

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
            return Result<bool>.Failure($"Failed to delete question paper: {ex.Message}");
        }
    }
}
