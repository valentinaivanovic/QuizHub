using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.QuizSolution;

namespace KvizWebServer.Mapping.ConversionModels
{
    public class QuestionSolutionDTOConversionHelper
    {
        public QuestionSolutionInformation QuestionSolutionInformation { get; set; }

        public QuestionSolutionDetailsBase QuestionSolutionDetailsBase { get; set; }

        public QuestionDetailsBase QuestionDetailsBase { get; set; }
    }
}