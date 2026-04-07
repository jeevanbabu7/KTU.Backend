using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Notes.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Notes.Queries.GetAllNotes;

public class GetAllNotesQueryHandler : IRequestHandler<GetAllNotesQuery, Result<List<NoteDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetAllNotesQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<NoteDto>>> Handle(GetAllNotesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var currentUserId = _currentUserService.UserId;

            var query = _context.Notes
                .Include(n => n.User)
                .Include(n => n.Subject)
                .Include(n => n.Module)
                .Include(n => n.Votes)
                .Where(n => !n.IsDeleted);

            if (request.SubjectId.HasValue)
            {
                query = query.Where(n => n.SubjectId == request.SubjectId.Value);
            }

            if (request.ModuleId.HasValue)
            {
                query = query.Where(n => n.ModuleId == request.ModuleId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.FileType))
            {
                query = query.Where(n => n.FileType == request.FileType);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var term = request.Search.Trim().ToLower();
                query = query.Where(n =>
                    n.Title.ToLower().Contains(term) ||
                    (n.Description != null && n.Description.ToLower().Contains(term)));
            }

            query = request.SortBy?.ToLower() switch
            {
                "oldest" => query.OrderBy(n => n.CreatedAt),
                "mostdownloaded" => query.OrderByDescending(n => n.DownloadCount).ThenByDescending(n => n.CreatedAt),
                "title" => query.OrderBy(n => n.Title),
                _ => query.OrderByDescending(n => n.CreatedAt)
            };

            var notes = await query
                .Select(n => new NoteDto
                {
                    Id = n.Id,
                    Title = n.Title,
                    Description = n.Description,
                    SubjectId = n.SubjectId,
                    SubjectName = n.Subject != null ? n.Subject.Name : null,
                    ModuleId = n.ModuleId,
                    ModuleNumber = n.Module != null ? n.Module.OrderIndex : null,
                    FileId = n.FileId,
                    FileName = n.FileName,
                    FileUrl = n.FileUrl,
                    FileSize = n.FileSize,
                    FileType = n.FileType,
                    UserId = n.UserId,
                    UserName = n.User != null ? n.User.Name : null,
                    UserEmail = n.User != null ? n.User.Email : null,
                    DownloadCount = n.DownloadCount,
                    UpvoteCount = n.UpvoteCount,
                    UserVoteType = n.Votes.FirstOrDefault(v => v.UserId == currentUserId) != null
                        ? n.Votes.FirstOrDefault(v => v.UserId == currentUserId)!.Type.ToString()
                        : null,
                    CreatedAt = n.CreatedAt,
                    UpdatedAt = n.UpdatedAt
                })
                .ToListAsync(cancellationToken);

            return Result<List<NoteDto>>.Success(notes);
        }
        catch (Exception ex)
        {
            return Result<List<NoteDto>>.Failure($"Failed to retrieve notes: {ex.Message}");
        }
    }
}
