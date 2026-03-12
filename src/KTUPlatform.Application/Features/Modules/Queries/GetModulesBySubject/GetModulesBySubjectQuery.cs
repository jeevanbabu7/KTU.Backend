using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Modules.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Modules.Queries.GetModulesBySubject;

public class GetModulesBySubjectQuery : IRequest<Result<List<ModuleDto>>>
{
    public Guid SubjectId { get; set; }
}
