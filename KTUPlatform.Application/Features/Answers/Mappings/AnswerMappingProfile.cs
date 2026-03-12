using AutoMapper;
using KTUPlatform.Application.Features.Answers.DTOs;
using KTUPlatform.Domain.Entities;

namespace KTUPlatform.Application.Features.Answers.Mappings;

public class AnswerMappingProfile : Profile
{
    public AnswerMappingProfile()
    {
        CreateMap<Answer, AnswerDto>()
            .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User))
            .ForMember(dest => dest.Votes, opt => opt.MapFrom(src => src.Votes));

        CreateMap<User, UserDto>();

        CreateMap<Vote, VoteDto>()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => (int)src.Type));
    }
}
