namespace KTUPlatform.Application.Features.Browse.Queries.GetBranches;

public class BranchDto
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int SubjectCount { get; set; }
}