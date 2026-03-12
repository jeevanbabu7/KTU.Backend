namespace KTUPlatform.Application.Features.Subjects.DTOs;

public class SubjectDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int ModuleCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
