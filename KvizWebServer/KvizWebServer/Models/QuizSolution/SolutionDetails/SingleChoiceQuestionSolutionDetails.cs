using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.QuizSolution.UserAnswers;

namespace KvizWebServer.Models.QuizSolution.SolutionDetails
{
    public class SingleChoiceQuestionSolutionDetails : QuestionSolutionDetailsBase
    {
        public SingleChoiceQuestionUserAnswer SingleChoiceQuestionUserAnswer { get; set; }
    }
}
