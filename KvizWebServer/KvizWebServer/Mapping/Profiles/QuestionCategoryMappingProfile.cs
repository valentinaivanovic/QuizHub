using AutoMapper;
using KvizWebServer.DTO.QuestionCategory.Request;
using KvizWebServer.DTO.QuestionCategory.Response;
using KvizWebServer.Models.Quizzes;
using System.Linq;

namespace KvizWebServer.Mapping.Profiles
{
    public class QuestionCategoryMappingProfile : Profile
    {
        public QuestionCategoryMappingProfile()
        {
            CreateMap<QuestionCategory, QuestionCategoryDTO>().ForMember(dest => dest.Modifiable, opt => opt.MapFrom(src => src.QuestionInformations == null || !src.QuestionInformations.Any()));
            CreateMap<CreateQuestionCategoryDTO, QuestionCategory>();
            CreateMap<UpdateQuestionCategoryDTO, QuestionCategory>();
        }
    }
}