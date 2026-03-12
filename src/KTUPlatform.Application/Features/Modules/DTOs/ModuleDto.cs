namespace KTUPlatform.Application.Features.Modules.DTOs;

public class ModuleDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? OrderIndex { get; set; }
    public Guid SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public int NotesCount { get; set; }
    public int QuestionsCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
