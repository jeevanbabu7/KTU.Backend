using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Notes.DTOs;
using KTUPlatform.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Notes.Commands.CreateNote;

public class CreateNoteCommandHandler : IRequestHandler<CreateNoteCommand, Result<NoteDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IAppwriteStorageService _storageService;
    private readonly ICurrentUserService _currentUserService;

    public CreateNoteCommandHandler(
        IApplicationDbContext context,
        IMapper mapper,
        IAppwriteStorageService storageService,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _mapper = mapper;
        _storageService = storageService;
        _currentUserService = currentUserService;
    }

    public async Task<Result<NoteDto>> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Upload file to Appwrite
            var uploadResult = await _storageService.UploadFileAsync(
                request.File,
                bucketId: "notes",
                cancellationToken: cancellationToken);

            if (!uploadResult.IsSuccess)
            {
                return Result<NoteDto>.Failure(uploadResult.Error);
            }

            var resolvedModuleId = request.ModuleId;
            if (resolvedModuleId.HasValue && resolvedModuleId.Value == Guid.Empty)
            {
                resolvedModuleId = null;
            }

            if (resolvedModuleId.HasValue)
            {
                var moduleExistsForSubject = await _context.Modules.AnyAsync(
                    m => m.Id == resolvedModuleId.Value && m.SubjectId == request.SubjectId && !m.IsDeleted,
                    cancellationToken);

                if (!moduleExistsForSubject)
                {
                    resolvedModuleId = null;
                }
            }

            if (!resolvedModuleId.HasValue && request.ModuleNumber.HasValue && request.ModuleNumber.Value > 0)
            {
                var moduleNumber = request.ModuleNumber.Value;

                var existingModule = await _context.Modules
                    .FirstOrDefaultAsync(
                        m => m.SubjectId == request.SubjectId && !m.IsDeleted && m.OrderIndex == moduleNumber,
                        cancellationToken);

                if (existingModule is null)
                {
                    existingModule = new Module
                    {
                        Id = Guid.NewGuid(),
                        SubjectId = request.SubjectId,
                        Name = $"Module {moduleNumber}",
                        Description = $"Auto-created module {moduleNumber}",
                        OrderIndex = moduleNumber,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        IsDeleted = false
                    };

                    _context.Modules.Add(existingModule);
                }

                resolvedModuleId = existingModule.Id;
            }

            if (!resolvedModuleId.HasValue)
            {
                return Result<NoteDto>.Failure("Module selection is required.");
            }

            // Create Note entity with file metadata
            var note = new Note
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                SubjectId = request.SubjectId,
                ModuleId = resolvedModuleId,
                FileId = uploadResult.Data.FileId,
                FileName = uploadResult.Data.FileName,
                FileUrl = uploadResult.Data.FileUrl,
                FileSize = uploadResult.Data.FileSize,
                FileType = uploadResult.Data.FileType,
                UserId = _currentUserService.UserId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            // Save to database
            _context.Notes.Add(note);
            await _context.SaveChangesAsync(cancellationToken);

            // Map to NoteDto and return
            var noteDto = _mapper.Map<NoteDto>(note);
            return Result<NoteDto>.Success(noteDto);
        }
        catch (Exception ex)
        {
            return Result<NoteDto>.Failure($"Failed to create note: {ex.Message}");
        }
    }
}
