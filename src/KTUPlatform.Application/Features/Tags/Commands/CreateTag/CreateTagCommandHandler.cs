using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Tags.DTOs;
using KTUPlatform.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Tags.Commands.CreateTag;

public class CreateTagCommandHandler : IRequestHandler<CreateTagCommand, Result<TagDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateTagCommandHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<TagDto>> Handle(CreateTagCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Check if tag already exists
            var existingTag = await _context.Tags
                .FirstOrDefaultAsync(t => t.Name.ToLower() == request.Name.ToLower(), cancellationToken);

            if (existingTag != null)
            {
                return Result<TagDto>.Failure("Tag with this name already exists");
            }

            // Create new tag
            var tag = new Tag
            {
                Id = Guid.NewGuid(),
                Name = request.Name.ToLower().Trim(),
                Description = request.Description,
                CreatedAt = DateTime.UtcNow,
                UsageCount = 0
            };

            _context.Tags.Add(tag);
            await _context.SaveChangesAsync(cancellationToken);

            var tagDto = _mapper.Map<TagDto>(tag);
            return Result<TagDto>.Success(tagDto);
        }
        catch (Exception ex)
        {
            return Result<TagDto>.Failure($"Failed to create tag: {ex.Message}");
        }
    }
}
