using KTUPlatform.Application.Common.Models;
using MediatR;

namespace KTUPlatform.Application.Features.Notes.Commands.DeleteNote;

public class DeleteNoteCommand : IRequest<Result<bool>>
{
    public Guid NoteId { get; set; }
}
