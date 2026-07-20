using AutoMapper;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Application.DTOs.Friends;

namespace LinkUpPro.Core.Application.Mappings
{
    public class FriendsProfile : Profile
    {
        public FriendsProfile()
        {
            CreateMap<FriendRequest, FriendRequestDto>()
                .ForMember(dest => dest.SenderFirstName, opt => opt.MapFrom(src => src.Sender.FirstName))
                .ForMember(dest => dest.SenderLastName, opt => opt.MapFrom(src => src.Sender.LastName))
                .ForMember(dest => dest.SenderUsername, opt => opt.MapFrom(src => src.Sender.UserName))
                .ForMember(dest => dest.SenderProfilePicturePath, opt => opt.MapFrom(src => src.Sender.ProfilePicturePath))
                .ForMember(dest => dest.ReceiverFirstName, opt => opt.MapFrom(src => src.Receiver.FirstName))
                .ForMember(dest => dest.ReceiverLastName, opt => opt.MapFrom(src => src.Receiver.LastName))
                .ForMember(dest => dest.ReceiverUsername, opt => opt.MapFrom(src => src.Receiver.UserName))
                .ForMember(dest => dest.ReceiverProfilePicturePath, opt => opt.MapFrom(src => src.Receiver.ProfilePicturePath))
                .ForMember(dest => dest.MutualFriendsCount, opt => opt.Ignore());
        }
    }
}
