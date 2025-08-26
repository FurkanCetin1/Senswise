using AutoMapper;
using Senswise.Business.DTOs;
using Senswise.Domain.Entities;

namespace Senswise.Business.Mappings;

public class UserMappingProfile : Profile
{
  public UserMappingProfile()
  {
    // Entity -> DTO
    CreateMap<User, UserDto>();

    // DTO -> Entity
    CreateMap<CreateUserDto, User>()
        .ForMember(dest => dest.Id, opt => opt.Ignore())
        .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
        .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

    CreateMap<UpdateUserDto, User>()
        .ForMember(dest => dest.Id, opt => opt.Ignore())
        .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
        .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));
  }
}
