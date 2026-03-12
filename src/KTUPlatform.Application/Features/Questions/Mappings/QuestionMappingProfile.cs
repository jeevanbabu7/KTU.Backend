using AutoMapper;
using KTUPlatform.Application.Features.Questions.DTOs;
using KTUPlatform.Domain.Entities;

namespace KTUPlatform.Application.Features.Questions.Mappings;

public class QuestionMappingProfile : Profile
{
    public QuestionMappingProfile()
    {
        CreateMap<Question, QuestionDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Name : null))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null))
            .ForMember(dest => dest.AnswerCount, opt => opt.MapFrom(src => src.Answers.Count(a => !a.IsDeleted)))
            .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => src.QuestionTags.Select(qt => qt.Tag.Name).ToList()))
            .ForMember(dest => dest.Answers, opt => opt.MapFrom(src => src.Answers.Where(a => !a.IsDeleted).OrderByDescending(a => a.IsAccepted).ThenByDescending(a => a.CreatedAt)));

        CreateMap<Answer, AnswerDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Name : null))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null));
    }
}
