using AutoMapper;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Application.DTOs.Notifications;

namespace LinkUpPro.Core.Application.Mappings
{
    public class NotificationsProfile : Profile
    {
        public NotificationsProfile()
        {
            CreateMap<Notification, NotificationDto>()
                .ForMember(dest => dest.ActorFirstName, opt => opt.MapFrom(src => src.Actor.FirstName))
                .ForMember(dest => dest.ActorLastName, opt => opt.MapFrom(src => src.Actor.LastName))
                .ForMember(dest => dest.ActorUsername, opt => opt.MapFrom(src => src.Actor.UserName))
                .ForMember(dest => dest.ActorProfilePicturePath, opt => opt.MapFrom(src => src.Actor.ProfilePicturePath))
                .ForMember(dest => dest.IsFriendWithCurrentUser, opt => opt.Ignore());
        }
    }
}
