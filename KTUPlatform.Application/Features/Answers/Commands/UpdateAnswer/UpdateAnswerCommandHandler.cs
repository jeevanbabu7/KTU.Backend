using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Answers.DTOs;
using KTUPlatform.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Answers.Commands.UpdateAnswer;

public class UpdateAnswerCommandHandler : IRequestHandler<UpdateAnswerCommand, Result<AnswerDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public UpdateAnswerCommandHandler(
        IApplicationDbContext context,
        IMapper mapper,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Result<AnswerDto>> Handle(UpdateAnswerCommand request, CancellationToken cancellationToken)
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
                return Result<AnswerDto>.Failure("You are not authorized to update this answer.");
            }

            // Update answer content
            answer.Content = request.Content;
            answer.UpdatedAt = DateTime.UtcNow;

            // Save changes
            await _context.SaveChangesAsync(cancellationToken);

            // Reload with navigation properties
            var updatedAnswer = await _context.Answers
                .Include(a => a.User)
                .Include(a => a.Votes)
                .FirstOrDefaultAsync(a => a.Id == answer.Id, cancellationToken);

            // Map to AnswerDto and return
            var answerDto = _mapper.Map<AnswerDto>(updatedAnswer);
            return Result<AnswerDto>.Success(answerDto);
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result<AnswerDto>.Failure($"Failed to update answer: {ex.Message}");
        }
    }
}
