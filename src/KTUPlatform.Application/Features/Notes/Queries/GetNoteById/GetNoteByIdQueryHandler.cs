using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Notes.DTOs;
using KTUPlatform.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Notes.Queries.GetNoteById;

public class GetNoteByIdQueryHandler : IRequestHandler<GetNoteByIdQuery, Result<NoteDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetNoteByIdQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<NoteDto>> Handle(GetNoteByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Find note by ID and include User navigation property
            var note = await _context.Notes
                .Include(n => n.User)
                .FirstOrDefaultAsync(n => n.Id == request.NoteId && !n.IsDeleted, cancellationToken);

            // Throw NotFoundException if not found
            if (note == null)
            {
                throw new NotFoundException("Note", request.NoteId);
            }

            // Map to NoteDto
            var noteDto = _mapper.Map<NoteDto>(note);

            return Result<NoteDto>.Success(noteDto);
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result<NoteDto>.Failure($"Failed to retrieve note: {ex.Message}");
        }
    }
}
