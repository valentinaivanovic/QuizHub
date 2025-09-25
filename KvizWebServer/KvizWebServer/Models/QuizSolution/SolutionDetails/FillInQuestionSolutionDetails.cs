using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.QuizSolution.UserAnswers;

namespace KvizWebServer.Models.QuizSolution.SolutionDetails
{
    public class FillInQuestionSolutionDetails : QuestionSolutionDetailsBase
    {
        public FillInQuestionUserAnswer FillInQuestionUserAnswer { get; set; }
    }
}
