using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Modules.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Modules.Commands.UpdateModule;

public class UpdateModuleCommandHandler : IRequestHandler<UpdateModuleCommand, Result<ModuleDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdateModuleCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<ModuleDto>> Handle(UpdateModuleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var module = await _context.Modules
                .Include(m => m.Subject)
                .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);

            if (module == null)
            {
                return Result<ModuleDto>.Failure("Module not found");
            }

            module.Name = request.Name;
            module.Description = request.Description;
            module.OrderIndex = request.OrderIndex;

            await _context.SaveChangesAsync(cancellationToken);

            var moduleDto = _mapper.Map<ModuleDto>(module);

            return Result<ModuleDto>.Success(moduleDto);
        }
        catch (Exception ex)
        {
            return Result<ModuleDto>.Failure($"Failed to update module: {ex.Message}");
        }
    }
}
