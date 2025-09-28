using AutoMapper;
using KvizWebServer.DTO.Answer.Request;
using KvizWebServer.DTO.Answer.Response;
using KvizWebServer.DTO.Quiz.Answer.Response;
using KvizWebServer.Models.Quizzes.Answer;

namespace KvizWebServer.Mapping.Profiles
{
    public class QuizAnswerMappingProfile : Profile
    {
        public QuizAnswerMappingProfile()
        {
            CreateMap<CreateAnswerDTO, SingleChoiceQuestionAnswer>();
            CreateMap<CreateAnswerDTO, MultipleChoiceQuestionAnswer>();
            CreateMap<CreateAnswerDTO, FillInQuestionAnswer>();
            CreateMap<CreateAnswerDTO, TrueFalseQuestionAnswer>();

            CreateMap<UpdateAnswerDTO, SingleChoiceQuestionAnswer>().ForMember(dest => dest.IsCorrect, opt => opt.MapFrom((src, dest) => src.IsCorrect ?? dest.IsCorrect));
            CreateMap<UpdateAnswerDTO, MultipleChoiceQuestionAnswer>().ForMember(dest => dest.IsCorrect, opt => opt.MapFrom((src, dest) => src.IsCorrect ?? dest.IsCorrect));
            CreateMap<UpdateAnswerDTO, FillInQuestionAnswer>().ForMember(dest => dest.IsCorrect, opt => opt.MapFrom((src, dest) => src.IsCorrect ?? dest.IsCorrect));
            CreateMap<UpdateAnswerDTO, TrueFalseQuestionAnswer>().ForMember(dest => dest.IsCorrect, opt => opt.MapFrom((src, dest) => src.IsCorrect ?? dest.IsCorrect));

            CreateMap<SingleChoiceQuestionAnswer, SimplifiedAnswerDTO>();
            CreateMap<MultipleChoiceQuestionAnswer, SimplifiedAnswerDTO>();
            CreateMap<FillInQuestionAnswer, SimplifiedAnswerDTO>();
            CreateMap<TrueFalseQuestionAnswer, SimplifiedAnswerDTO>();


            CreateMap<SingleChoiceQuestionAnswer, AnswerDTO>().ForMember(dest => dest.IsCorrect, opt =>
            {
                opt.Condition((src, dest, srcMember, destMember, context) =>
                    srcMember != null &&
                    context.Options.Items.ContainsKey("IncludeDetails") &&
                    (bool)context.Options.Items["IncludeDetails"]);
            });

            CreateMap<MultipleChoiceQuestionAnswer, AnswerDTO>().ForMember(dest => dest.IsCorrect, opt =>
            {
                opt.Condition((src, dest, srcMember, destMember, context) =>
                    srcMember != null &&
                    context.Options.Items.ContainsKey("IncludeDetails") &&
                    (bool)context.Options.Items["IncludeDetails"]);
            });

            CreateMap<FillInQuestionAnswer, AnswerDTO>().ForMember(dest => dest.IsCorrect, opt =>
            {
                opt.Condition((src, dest, srcMember, destMember, context) =>
                    srcMember != null &&
                    context.Options.Items.ContainsKey("IncludeDetails") &&
                    (bool)context.Options.Items["IncludeDetails"]);
            });

            CreateMap<TrueFalseQuestionAnswer, AnswerDTO>().ForMember(dest => dest.IsCorrect, opt =>
            {
                opt.Condition((src, dest, srcMember, destMember, context) =>
                    srcMember != null &&
                    context.Options.Items.ContainsKey("IncludeDetails") &&
                    (bool)context.Options.Items["IncludeDetails"]);
            });
        }
    }
}
