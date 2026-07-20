using AutoMapper;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Application.DTOs;
using LinkUpPro.Core.Application.ViewModels.Auth;

namespace LinkUpPro.Core.Application.Mappings
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserDto>().ReverseMap();
            
            CreateMap<RegisterViewModel, User>()
                .ForMember(dest => dest.ProfilePicturePath, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.LastActivationEmailSent, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());
        }
    }
}
