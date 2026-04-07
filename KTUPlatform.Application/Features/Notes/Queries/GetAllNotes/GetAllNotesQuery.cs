using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Notes.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Notes.Queries.GetAllNotes;

public class GetAllNotesQuery : IRequest<Result<List<NoteDto>>>
{
    public Guid? SubjectId { get; set; }
    public Guid? ModuleId { get; set; }
    public string? FileType { get; set; }
    public string? Search { get; set; }
    public string? SortBy { get; set; }
}
