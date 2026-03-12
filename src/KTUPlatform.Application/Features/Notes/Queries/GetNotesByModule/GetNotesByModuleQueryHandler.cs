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

    public GetNotesByModuleQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<NoteDto>>> Handle(GetNotesByModuleQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Query notes by ModuleId and include User navigation property
            var notes = await _context.Notes
                .Include(n => n.User)
                .Where(n => n.ModuleId == request.ModuleId && !n.IsDeleted)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync(cancellationToken);

            // Map to List<NoteDto>
            var noteDtos = _mapper.Map<List<NoteDto>>(notes);

            return Result<List<NoteDto>>.Success(noteDtos);
        }
        catch (Exception ex)
        {
            return Result<List<NoteDto>>.Failure($"Failed to retrieve notes: {ex.Message}");
        }
    }
}
