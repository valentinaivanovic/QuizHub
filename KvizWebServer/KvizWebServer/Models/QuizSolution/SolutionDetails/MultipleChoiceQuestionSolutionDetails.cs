using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.QuizSolution.UserAnswers;
using System.Collections.Generic;

namespace KvizWebServer.Models.QuizSolution.SolutionDetails
{
    public class MultipleChoiceQuestionSolutionDetails : QuestionSolutionDetailsBase
    {
        public List<MultipleChoiceQuestionUserAnswer> UserAnswers { get; set; }
    }
}
