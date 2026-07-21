using AutoMapper;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Application.DTOs.Battleship;

namespace LinkUpPro.Core.Application.Mappings
{
    public class BattleshipProfile : Profile
    {
        public BattleshipProfile()
        {
            CreateMap<BattleshipMatch, MatchDto>()
                .ForMember(dest => dest.Player1Username, opt => opt.MapFrom(src => src.Player1.UserName))
                .ForMember(dest => dest.Player1FirstName, opt => opt.MapFrom(src => src.Player1.FirstName))
                .ForMember(dest => dest.Player1LastName, opt => opt.MapFrom(src => src.Player1.LastName))
                .ForMember(dest => dest.Player1ProfilePicture, opt => opt.MapFrom(src => src.Player1.ProfilePicturePath))
                .ForMember(dest => dest.Player2Username, opt => opt.MapFrom(src => src.Player2.UserName))
                .ForMember(dest => dest.Player2FirstName, opt => opt.MapFrom(src => src.Player2.FirstName))
                .ForMember(dest => dest.Player2LastName, opt => opt.MapFrom(src => src.Player2.LastName))
                .ForMember(dest => dest.Player2ProfilePicture, opt => opt.MapFrom(src => src.Player2.ProfilePicturePath))
                .ForMember(dest => dest.WinnerUsername, opt => opt.MapFrom(src => src.Winner != null ? src.Winner.UserName : null))
                .ForMember(dest => dest.Ships, opt => opt.MapFrom(src => src.Ships))
                .ForMember(dest => dest.Attacks, opt => opt.MapFrom(src => src.Attacks));

            CreateMap<MatchShip, MatchShipDto>();
            CreateMap<MatchAttack, MatchAttackDto>();
        }
    }
}
