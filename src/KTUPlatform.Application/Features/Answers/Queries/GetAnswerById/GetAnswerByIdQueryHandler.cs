using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Answers.DTOs;
using KTUPlatform.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Answers.Queries.GetAnswerById;

public class GetAnswerByIdQueryHandler : IRequestHandler<GetAnswerByIdQuery, Result<AnswerDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetAnswerByIdQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<AnswerDto>> Handle(GetAnswerByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Find answer by ID and include User and Votes navigation properties
            var answer = await _context.Answers
                .Include(a => a.User)
                .Include(a => a.Votes)
                .FirstOrDefaultAsync(a => a.Id == request.AnswerId && !a.IsDeleted, cancellationToken);

            // Throw NotFoundException if not found
            if (answer == null)
            {
                throw new NotFoundException("Answer", request.AnswerId);
            }

            // Map to AnswerDto
            var answerDto = _mapper.Map<AnswerDto>(answer);

            return Result<AnswerDto>.Success(answerDto);
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result<AnswerDto>.Failure($"Failed to retrieve answer: {ex.Message}");
        }
    }
}
