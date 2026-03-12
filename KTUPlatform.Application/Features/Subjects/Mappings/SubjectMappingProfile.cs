using AutoMapper;
using KTUPlatform.Application.Features.Subjects.DTOs;
using KTUPlatform.Domain.Entities;

namespace KTUPlatform.Application.Features.Subjects.Mappings;

public class SubjectMappingProfile : Profile
{
    public SubjectMappingProfile()
    {
        CreateMap<Subject, SubjectDto>()
            .ForMember(dest => dest.ModuleCount, opt => opt.MapFrom(src => src.Modules.Count));
    }
}
