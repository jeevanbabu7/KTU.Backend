using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.QuestionPapers.DTOs;
using KTUPlatform.Domain.Entities;
using MediatR;

namespace KTUPlatform.Application.Features.QuestionPapers.Commands.CreateQuestionPaper;

public class CreateQuestionPaperCommandHandler : IRequestHandler<CreateQuestionPaperCommand, Result<QuestionPaperDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IAppwriteStorageService _storageService;
    private readonly ICurrentUserService _currentUserService;

    public CreateQuestionPaperCommandHandler(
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

    public async Task<Result<QuestionPaperDto>> Handle(CreateQuestionPaperCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Upload file to Appwrite
            var uploadResult = await _storageService.UploadFileAsync(
                request.File,
                bucketId: "question-papers",
                cancellationToken: cancellationToken);

            if (!uploadResult.IsSuccess)
            {
                return Result<QuestionPaperDto>.Failure(uploadResult.Error);
            }

            // Create QuestionPaper entity with file metadata
            var questionPaper = new QuestionPaper
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                SubjectId = request.SubjectId,
                Year = request.Year,
                Semester = request.Semester,
                ExamType = request.ExamType,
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
            _context.QuestionPapers.Add(questionPaper);
            await _context.SaveChangesAsync(cancellationToken);

            // Map to QuestionPaperDto and return
            var questionPaperDto = _mapper.Map<QuestionPaperDto>(questionPaper);
            return Result<QuestionPaperDto>.Success(questionPaperDto);
        }
        catch (Exception ex)
        {
            return Result<QuestionPaperDto>.Failure($"Failed to create question paper: {ex.Message}");
        }
    }
}
