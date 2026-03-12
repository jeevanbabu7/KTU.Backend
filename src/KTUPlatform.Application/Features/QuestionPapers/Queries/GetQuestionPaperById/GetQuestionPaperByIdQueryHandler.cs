using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.QuestionPapers.DTOs;
using KTUPlatform.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.QuestionPapers.Queries.GetQuestionPaperById;

public class GetQuestionPaperByIdQueryHandler : IRequestHandler<GetQuestionPaperByIdQuery, Result<QuestionPaperDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetQuestionPaperByIdQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<QuestionPaperDto>> Handle(GetQuestionPaperByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Find question paper by ID and include User and Subject navigation properties
            var questionPaper = await _context.QuestionPapers
                .Include(qp => qp.User)
                .Include(qp => qp.Subject)
                .FirstOrDefaultAsync(qp => qp.Id == request.QuestionPaperId && !qp.IsDeleted, cancellationToken);

            // Throw NotFoundException if not found
            if (questionPaper == null)
            {
                throw new NotFoundException("Question Paper", request.QuestionPaperId);
            }

            // Map to QuestionPaperDto
            var questionPaperDto = _mapper.Map<QuestionPaperDto>(questionPaper);

            return Result<QuestionPaperDto>.Success(questionPaperDto);
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result<QuestionPaperDto>.Failure($"Failed to retrieve question paper: {ex.Message}");
        }
    }
}
