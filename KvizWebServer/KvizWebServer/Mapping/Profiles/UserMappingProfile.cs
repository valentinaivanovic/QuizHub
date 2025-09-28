using AutoMapper;
using KvizWebServer.DTO.User.Response;
using KvizWebServer.Models.User;
using QuizWebServer.DTO.User.Request;

namespace KvizWebServer.Mapping.Profiles
{
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            CreateMap<RegistrationRequestDTO, User>()
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.Image, opt => opt.Ignore());

            CreateMap<User, UserInformationResponseDTO>();
        }
    }
}