using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Notes.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Notes.Queries.GetNotesByModule;

public class GetNotesByModuleQuery : IRequest<Result<List<NoteDto>>>
{
    public Guid ModuleId { get; set; }
}
