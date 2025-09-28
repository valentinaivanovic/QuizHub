using AutoMapper;
using KvizWebServer.DTO.QuizQuestion.Request;
using KvizWebServer.DTO.QuizQuestion.Response;
using KvizWebServer.Mapping.ConversionModels;
using KvizWebServer.Mapping.Converters;

namespace KvizWebServer.Mapping.Profiles
{
    public class QuizQuestionMappingProfile : Profile
    {
        public QuizQuestionMappingProfile()
        {
            CreateMap<CreateQuestionDTO, QuestionConversionHelper>().ConvertUsing<QuestionFromDTOTypeConverter>();
            CreateMap<UpdateQuestionDTO, QuestionConversionHelper>().ConvertUsing<UpdateQuestionFromDTOTypeConverter>();
            CreateMap<QuestionConversionHelper, QuizQuestionDTO>().ConvertUsing<DTOFromQuestionTypeConverter>();
        }
    }
}
