using AutoMapper;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Tags.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Features.Tags.Queries.GetPopularTags;

public class GetPopularTagsQueryHandler : IRequestHandler<GetPopularTagsQuery, Result<List<TagDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetPopularTagsQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<TagDto>>> Handle(GetPopularTagsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var tags = await _context.Tags
                .Where(t => t.UsageCount > 0)
                .OrderByDescending(t => t.UsageCount)
                .Take(request.Limit)
                .ToListAsync(cancellationToken);

            var tagDtos = _mapper.Map<List<TagDto>>(tags);
            return Result<List<TagDto>>.Success(tagDtos);
        }
        catch (Exception ex)
        {
            return Result<List<TagDto>>.Failure($"Failed to retrieve popular tags: {ex.Message}");
        }
    }
}
