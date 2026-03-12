using AutoMapper;
using KTUPlatform.Application.Features.Modules.DTOs;
using KTUPlatform.Domain.Entities;

namespace KTUPlatform.Application.Features.Modules.Mappings;

public class ModuleMappingProfile : Profile
{
    public ModuleMappingProfile()
    {
        CreateMap<Module, ModuleDto>()
            .ForMember(dest => dest.SubjectName, opt => opt.MapFrom(src => src.Subject.Name))
            .ForMember(dest => dest.NotesCount, opt => opt.MapFrom(src => src.Notes.Count))
            .ForMember(dest => dest.QuestionsCount, opt => opt.MapFrom(src => src.Questions.Count));
    }
}
