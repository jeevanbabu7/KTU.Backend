using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Notes.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace KTUPlatform.Application.Features.Notes.Commands.CreateNote;

public class CreateNoteCommand : IRequest<Result<NoteDto>>
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid SubjectId { get; set; }
    public Guid? ModuleId { get; set; }
    public int? ModuleNumber { get; set; }
    public IFormFile File { get; set; } = null!;
}
