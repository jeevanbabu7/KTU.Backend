using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Notes.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Notes.Queries.GetNotesByModule;

public class GetNotesByModuleQueryHandler : IRequestHandler<GetNotesByModuleQuery, Result<List<NoteDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public GetNotesByModuleQueryHandler(
        IApplicationDbContext context,
        IMapper mapper,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<NoteDto>>> Handle(GetNotesByModuleQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var currentUserId = _currentUserService.UserId;

            // Query notes by ModuleId and include User and Votes navigation properties
            var notes = await _context.Notes
                .Include(n => n.User)
                .Include(n => n.Votes)
                .Where(n => n.ModuleId == request.ModuleId && !n.IsDeleted)
                .OrderByDescending(n => n.UpvoteCount)
                .ThenByDescending(n => n.CreatedAt)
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
