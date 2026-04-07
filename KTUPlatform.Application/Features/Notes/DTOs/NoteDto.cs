namespace KTUPlatform.Application.Features.Notes.DTOs;

public class NoteDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid SubjectId { get; set; }
    public string? SubjectName { get; set; }
    public Guid? ModuleId { get; set; }
    public int? ModuleNumber { get; set; }
    public string FileId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string FileType { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
    public int DownloadCount { get; set; }
    public int UpvoteCount { get; set; }
    public string? UserVoteType { get; set; } // "Upvote", "Downvote", or null
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
