using AutoMapper;
using KTUPlatform.Application.Features.Comments.DTOs;
using KTUPlatform.Domain.Entities;

namespace KTUPlatform.Application.Features.Comments.Mappings;

public class CommentMappingProfile : Profile
{
    public CommentMappingProfile()
    {
        CreateMap<Comment, CommentDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.Name))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User.Email))
            .ForMember(dest => dest.Replies, opt => opt.MapFrom(src => src.Replies));
    }
}
