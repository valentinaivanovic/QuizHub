using AutoMapper;
using KvizWebServer.DTO.QuizSolutionAttempt.Request;
using KvizWebServer.DTO.QuizSolutionAttempt.Response;
using KvizWebServer.Mapping.ConversionModels;
using KvizWebServer.Mapping.Converters;
using KvizWebServer.Models.QuizSolution;
using System.Linq;

namespace KvizWebServer.Mapping.Profiles
{
    public class QuizSolutionMappingProfile : Profile
    {
        public QuizSolutionMappingProfile()
        {
            CreateMap<SolveQuizDTO, QuizSolutionConvertionHelper>().ConvertUsing<QuizSolutionFromDTOTypeConverter>();

            CreateMap<QuizSolutionAttempt, QuizSolutionAttemptDTO>().ForMember(dest => dest.QuestionSolutions, opt => opt.MapFrom(src => src.QuestionSolutionInformations.Select(q => q.QuestionSolutionInformationID).ToList()));

            CreateMap<QuizSolutionAttempt, QuizSolutionAttemptInfoDTO>().ForMember(dest => dest.QuizTitle, opt => opt.MapFrom(src => src.Quiz.Title))
                                                                        .ForMember(dest => dest.QuizDescription, opt => opt.MapFrom(src => src.Quiz.Description))
                                                                        .ForMember(dest => dest.DifficultyLevel, opt => opt.MapFrom(src => src.Quiz.DifficultyLevel));

            CreateMap<QuestionSolutionDTOConversionHelper, QuestionSolutionDTO>().ConvertUsing<QuestionSolutionDTOFromQuestionSolutionInformationTypeConverter>();

            CreateMap<QuizSolutionAttempt, QuizSolutionTopListElement>().ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Username))
                                                                       .ForMember(dest => dest.Points, opt => opt.MapFrom(src => src.ScorePoints))
                                                                       .ForMember(dest => dest.SolutionTime, opt => opt.MapFrom(src => src.AttemptDate));
        }
    }
}