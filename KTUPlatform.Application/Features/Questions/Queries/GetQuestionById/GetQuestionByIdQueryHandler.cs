using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Questions.DTOs;
using KTUPlatform.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Questions.Queries.GetQuestionById;

public class GetQuestionByIdQueryHandler : IRequestHandler<GetQuestionByIdQuery, Result<QuestionDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetQuestionByIdQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<QuestionDto>> Handle(GetQuestionByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Find question by ID and include related entities
            var question = await _context.Questions
                .Include(q => q.User)
                .Include(q => q.Answers.Where(a => !a.IsDeleted))
                    .ThenInclude(a => a.User)
                .Include(q => q.QuestionTags)
                    .ThenInclude(qt => qt.Tag)
                .FirstOrDefaultAsync(q => q.Id == request.QuestionId && !q.IsDeleted, cancellationToken);

            if (question == null)
            {
                throw new NotFoundException("Question", request.QuestionId);
            }

            // Increment view count
            question.ViewCount++;
            await _context.SaveChangesAsync(cancellationToken);

            // Map to QuestionDto
            var questionDto = _mapper.Map<QuestionDto>(question);

            return Result<QuestionDto>.Success(questionDto);
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result<QuestionDto>.Failure($"Failed to retrieve question: {ex.Message}");
        }
    }
}
