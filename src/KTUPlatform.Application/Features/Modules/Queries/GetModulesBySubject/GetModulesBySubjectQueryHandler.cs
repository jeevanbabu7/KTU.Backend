using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Modules.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Modules.Queries.GetModulesBySubject;

public class GetModulesBySubjectQueryHandler : IRequestHandler<GetModulesBySubjectQuery, Result<List<ModuleDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetModulesBySubjectQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<ModuleDto>>> Handle(GetModulesBySubjectQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var modules = await _context.Modules
                .Include(m => m.Subject)
                .Include(m => m.Notes)
                .Include(m => m.Questions)
                .Where(m => m.SubjectId == request.SubjectId)
                .OrderBy(m => m.OrderIndex)
                .ThenBy(m => m.Name)
                .ToListAsync(cancellationToken);

            var moduleDtos = _mapper.Map<List<ModuleDto>>(modules);

            return Result<List<ModuleDto>>.Success(moduleDtos);
        }
        catch (Exception ex)
        {
            return Result<List<ModuleDto>>.Failure($"Failed to retrieve modules: {ex.Message}");
        }
    }
}
