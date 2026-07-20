using AutoMapper;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Application.DTOs.Posts;

namespace LinkUpPro.Core.Application.Mappings
{
    public class PostsProfile : Profile
    {
        public PostsProfile()
        {
            CreateMap<Post, PostDto>()
                .ForMember(dest => dest.UserFirstName, opt => opt.MapFrom(src => src.User.FirstName))
                .ForMember(dest => dest.UserLastName, opt => opt.MapFrom(src => src.User.LastName))
                .ForMember(dest => dest.UserUsername, opt => opt.MapFrom(src => src.User.UserName))
                .ForMember(dest => dest.UserProfilePicturePath, opt => opt.MapFrom(src => src.User.ProfilePicturePath))
                .ForMember(dest => dest.Comments, opt => opt.Ignore())
                .ForMember(dest => dest.LikesCount, opt => opt.Ignore())
                .ForMember(dest => dest.DislikesCount, opt => opt.Ignore())
                .ForMember(dest => dest.CurrentUserReaction, opt => opt.Ignore());

            CreateMap<Comment, CommentDto>()
                .ForMember(dest => dest.SenderFirstName, opt => opt.MapFrom(src => src.Sender.FirstName))
                .ForMember(dest => dest.SenderLastName, opt => opt.MapFrom(src => src.Sender.LastName))
                .ForMember(dest => dest.SenderUsername, opt => opt.MapFrom(src => src.Sender.UserName))
                .ForMember(dest => dest.SenderProfilePicturePath, opt => opt.MapFrom(src => src.Sender.ProfilePicturePath))
                .ForMember(dest => dest.Replies, opt => opt.Ignore())
                .ForMember(dest => dest.IsFriendWithCurrentUser, opt => opt.Ignore());
        }
    }
}
