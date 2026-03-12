using AutoMapper;
using KTUPlatform.Application.Features.Tags.DTOs;
using KTUPlatform.Domain.Entities;

namespace KTUPlatform.Application.Features.Tags.Mappings;

public class TagMappingProfile : Profile
{
    public TagMappingProfile()
    {
        CreateMap<Tag, TagDto>();
    }
}
