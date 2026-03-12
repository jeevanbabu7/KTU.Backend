using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Notes.Commands.DeleteNote;

public class DeleteNoteCommandHandler : IRequestHandler<DeleteNoteCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly IAppwriteStorageService _storageService;
    private readonly ICurrentUserService _currentUserService;

    public DeleteNoteCommandHandler(
        IApplicationDbContext context,
        IAppwriteStorageService storageService,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _storageService = storageService;
        _currentUserService = currentUserService;
    }

    public async Task<Result<bool>> Handle(DeleteNoteCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Find note by ID
            var note = await _context.Notes
                .FirstOrDefaultAsync(n => n.Id == request.NoteId && !n.IsDeleted, cancellationToken);

            if (note == null)
            {
                throw new NotFoundException("Note", request.NoteId);
            }

            // Verify user owns the note
            if (note.UserId != _currentUserService.UserId)
            {
                return Result<bool>.Failure("You do not have permission to delete this note.");
            }

            // Delete file from Appwrite
            if (!string.IsNullOrEmpty(note.FileId))
            {
                var deleteResult = await _storageService.DeleteFileAsync(
                    note.FileId,
                    bucketId: "notes",
                    cancellationToken: cancellationToken);

                if (!deleteResult.IsSuccess)
                {
                    // Log the error but continue with soft delete
                    // You might want to implement proper logging here
                }
            }

            // Soft delete note
            note.IsDeleted = true;
            note.UpdatedAt = DateTime.UtcNow;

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
            return Result<bool>.Failure($"Failed to delete note: {ex.Message}");
        }
    }
}
