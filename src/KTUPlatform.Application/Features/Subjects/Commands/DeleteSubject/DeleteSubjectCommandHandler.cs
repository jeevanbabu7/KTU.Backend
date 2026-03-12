using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Subjects.Commands.DeleteSubject;

public class DeleteSubjectCommandHandler : IRequestHandler<DeleteSubjectCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;

    public DeleteSubjectCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(DeleteSubjectCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var subject = await _context.Subjects
                .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

            if (subject == null)
            {
                return Result<bool>.Failure("Subject not found");
            }

            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Failed to delete subject: {ex.Message}");
        }
    }
}
