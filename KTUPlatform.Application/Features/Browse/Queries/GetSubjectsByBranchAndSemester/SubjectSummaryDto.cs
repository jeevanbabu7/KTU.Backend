namespace KTUPlatform.Application.Features.Browse.Queries.GetSubjectsByBranchAndSemester;

public class SubjectSummaryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? Credits { get; set; }
    public int NotesCount { get; set; }
}
