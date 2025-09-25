using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.QuizSolution.SolutionDetails;

namespace KvizWebServer.Models.QuizSolution.UserAnswers
{
    public class MultipleChoiceQuestionUserAnswer : UserAnswerBase
    {
        public int MultipleChoiceQuestionSolutionDetailsID { get; set; }

        public MultipleChoiceQuestionSolutionDetails MultipleChoiceQuestionSolutionDetails { get; set; }
    }
}
