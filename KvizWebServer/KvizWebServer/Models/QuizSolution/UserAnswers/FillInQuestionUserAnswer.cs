using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.QuizSolution.SolutionDetails;

namespace KvizWebServer.Models.QuizSolution.UserAnswers
{
    public class FillInQuestionUserAnswer : UserAnswerBase
    {
        public int FillInQuestionSolutionDetailsID { get; set; }

        public FillInQuestionSolutionDetails FillInQuestionSolutionDetails { get; set; }
    }
}
