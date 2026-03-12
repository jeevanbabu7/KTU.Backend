using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Questions.DTOs;
using KTUPlatform.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Questions.Commands.CreateQuestion;

public class CreateQuestionCommandHandler : IRequestHandler<CreateQuestionCommand, Result<QuestionDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public CreateQuestionCommandHandler(
        IApplicationDbContext context,
        IMapper mapper,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Result<QuestionDto>> Handle(CreateQuestionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Create Question entity
            var question = new Question
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Content = request.Content,
                SubjectId = request.SubjectId,
                ModuleId = request.ModuleId,
                UserId = _currentUserService.UserId,
                ViewCount = 0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            // Handle tags
            if (request.Tags != null && request.Tags.Any())
            {
                foreach (var tagName in request.Tags.Distinct())
                {
                    // Find or create tag
                    var tag = await _context.Tags
                        .FirstOrDefaultAsync(t => t.Name.ToLower() == tagName.ToLower() && !t.IsDeleted, cancellationToken);

                    if (tag == null)
                    {
                        tag = new Tag
                        {
                            Id = Guid.NewGuid(),
                            Name = tagName,
                            CreatedAt = DateTime.UtcNow,
                            IsDeleted = false
                        };
                        _context.Tags.Add(tag);
                    }

                    // Add QuestionTag relationship
                    var questionTag = new QuestionTag
                    {
                        QuestionId = question.Id,
                        TagId = tag.Id
                    };
                    question.QuestionTags.Add(questionTag);
                }
            }

            // Save to database
            _context.Questions.Add(question);
            await _context.SaveChangesAsync(cancellationToken);

            // Load the question with related data
            var createdQuestion = await _context.Questions
                .Include(q => q.User)
                .Include(q => q.QuestionTags)
                    .ThenInclude(qt => qt.Tag)
                .FirstOrDefaultAsync(q => q.Id == question.Id, cancellationToken);

            // Map to QuestionDto
            var questionDto = _mapper.Map<QuestionDto>(createdQuestion);

            return Result<QuestionDto>.Success(questionDto);
        }
        catch (Exception ex)
        {
            return Result<QuestionDto>.Failure($"Failed to create question: {ex.Message}");
        }
    }
}
