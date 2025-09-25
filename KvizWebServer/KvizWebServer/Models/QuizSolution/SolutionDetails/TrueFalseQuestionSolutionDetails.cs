using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.QuizSolution.UserAnswers;

namespace KvizWebServer.Models.QuizSolution.SolutionDetails
{
    public class TrueFalseQuestionSolutionDetails : QuestionSolutionDetailsBase
    {
        public TrueFalseQuestionUserAnswer TrueFalseQuestionUserAnswer { get; set; }
    }
}
