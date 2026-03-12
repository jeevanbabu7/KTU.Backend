using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Modules.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Modules.Queries.GetModuleById;

public class GetModuleByIdQueryHandler : IRequestHandler<GetModuleByIdQuery, Result<ModuleDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetModuleByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<ModuleDto>> Handle(GetModuleByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var module = await _context.Modules
                .Include(m => m.Subject)
                .Include(m => m.Notes)
                .Include(m => m.Questions)
                .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);

            if (module == null)
            {
                return Result<ModuleDto>.Failure("Module not found");
            }

            var moduleDto = _mapper.Map<ModuleDto>(module);

            return Result<ModuleDto>.Success(moduleDto);
        }
        catch (Exception ex)
        {
            return Result<ModuleDto>.Failure($"Failed to retrieve module: {ex.Message}");
        }
    }
}
