using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.QuizSolution.SolutionDetails;

namespace KvizWebServer.Models.QuizSolution.UserAnswers
{
    public class TrueFalseQuestionUserAnswer : UserAnswerBase
    {
        public int TrueFalseQuestionSolutionDetailsID { get; set; }

        public TrueFalseQuestionSolutionDetails TrueFalseQuestionSolutionDetails { get; set; }
    }
}
