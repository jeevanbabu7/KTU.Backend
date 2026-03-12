using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Tags.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Tags.Queries.GetAllTags;

public class GetAllTagsQuery : IRequest<Result<List<TagDto>>>
{
}
