using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Tags.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Tags.Queries.GetPopularTags;

public class GetPopularTagsQuery : IRequest<Result<List<TagDto>>>
{
    public int Limit { get; set; } = 20;
}
