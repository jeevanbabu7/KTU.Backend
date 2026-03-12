namespace KTUPlatform.Application.Features.StudyGroups.DTOs;

public class StudyGroupMemberDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
    public DateTime JoinedAt { get; set; }
    public bool IsActive { get; set; }
}
