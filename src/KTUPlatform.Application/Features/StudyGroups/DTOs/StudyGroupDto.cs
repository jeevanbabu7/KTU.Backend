namespace KTUPlatform.Application.Features.StudyGroups.DTOs;

public class StudyGroupDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid SubjectId { get; set; }
    public string? SubjectName { get; set; }
    public int MaxMembers { get; set; }
    public int CurrentMemberCount { get; set; }
    public Guid CreatorId { get; set; }
    public string? CreatorName { get; set; }
    public string? CreatorEmail { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<StudyGroupMemberDto> Members { get; set; } = new();
}
