using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Modules.Commands.DeleteModule;

public class DeleteModuleCommandHandler : IRequestHandler<DeleteModuleCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;

    public DeleteModuleCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(DeleteModuleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var module = await _context.Modules
                .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);

            if (module == null)
            {
                return Result<bool>.Failure("Module not found");
            }

            _context.Modules.Remove(module);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Failed to delete module: {ex.Message}");
        }
    }
}
