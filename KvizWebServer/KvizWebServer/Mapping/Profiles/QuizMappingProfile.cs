using AutoMapper;
using KvizWebServer.DTO.Quiz.Request;
using KvizWebServer.DTO.Quiz.Response;
using KvizWebServer.Models.Quizzes;
using System.Linq;

namespace KvizWebServer.Mapping.Profiles
{
    public class QuizMappingProfile : Profile
    {
        public QuizMappingProfile()
        {
            CreateMap<CreateQuizDTO, Quiz>();
            CreateMap<Quiz, QuizDTO>().ForMember(dest => dest.QuestionsID, opt => opt.MapFrom(src => src.QuestionInformations.Select(q => q.QuestionInformationID).ToList()))
                                      .ForMember(dest => dest.Modifiable, opt => opt.MapFrom(src => src.QuizSolutionAttempts == null || !src.QuizSolutionAttempts.Any()));

            CreateMap<UpdateQuizDTO, Quiz>().ForMember(dest => dest.TimeLimit, opt => opt.Condition(src => src.TimeLimit.HasValue))
                                            .ForMember(dest => dest.Available, opt => opt.Condition(src => src.Available.HasValue))
                                            .ForMember(dest => dest.DifficultyLevel, opt => opt.Condition(src => src.DifficultyLevel.HasValue))
                                            .ForAllOtherMembers(opt => opt.Condition((src, dest, srcMember, destMember) => srcMember != null));
        }
    }
}