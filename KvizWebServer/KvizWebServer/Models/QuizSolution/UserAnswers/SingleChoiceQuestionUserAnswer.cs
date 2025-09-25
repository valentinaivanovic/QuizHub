using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.QuizSolution.SolutionDetails;

namespace KvizWebServer.Models.QuizSolution.UserAnswers
{
    public class SingleChoiceQuestionUserAnswer : UserAnswerBase
    {
        public int SingleChoiceQuestionSolutionDetailsID { get; set; }

        public SingleChoiceQuestionSolutionDetails SingleChoiceQuestionSolutionDetails { get; set; }
    }
}
