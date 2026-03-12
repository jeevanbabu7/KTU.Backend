using AutoMapper;
using KTUPlatform.Application.Features.Notes.DTOs;
using KTUPlatform.Domain.Entities;

namespace KTUPlatform.Application.Features.Notes.Mappings;

public class NoteMappingProfile : Profile
{
    public NoteMappingProfile()
    {
        CreateMap<Note, NoteDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Name : null))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null));
    }
}
