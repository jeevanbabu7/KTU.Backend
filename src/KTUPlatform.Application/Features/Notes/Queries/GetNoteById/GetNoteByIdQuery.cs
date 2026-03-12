using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Notes.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Notes.Queries.GetNoteById;

public class GetNoteByIdQuery : IRequest<Result<NoteDto>>
{
    public Guid NoteId { get; set; }
}
