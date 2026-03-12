using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Modules.DTOs;
using KTUPlatform.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Modules.Commands.CreateModule;

public class CreateModuleCommandHandler : IRequestHandler<CreateModuleCommand, Result<ModuleDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateModuleCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<ModuleDto>> Handle(CreateModuleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var subjectExists = await _context.Subjects
                .AnyAsync(s => s.Id == request.SubjectId, cancellationToken);

            if (!subjectExists)
            {
                return Result<ModuleDto>.Failure("Subject not found");
            }

            var module = new Module
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                OrderIndex = request.OrderIndex,
                SubjectId = request.SubjectId
            };

            _context.Modules.Add(module);
            await _context.SaveChangesAsync(cancellationToken);

            // Reload with includes for mapping
            module = await _context.Modules
                .Include(m => m.Subject)
                .FirstAsync(m => m.Id == module.Id, cancellationToken);

            var moduleDto = _mapper.Map<ModuleDto>(module);

            return Result<ModuleDto>.Success(moduleDto);
        }
        catch (Exception ex)
        {
            return Result<ModuleDto>.Failure($"Failed to create module: {ex.Message}");
        }
    }
}
