using KvizWebServer.Models.QuizSolution;

namespace KvizWebServer.Models.Abstraction
{
    public abstract class QuestionSolutionDetailsBase
    {
        public int QuestionSolutionDetailsID;

        public int QuestionSolutionInformationID;

        public QuestionSolutionInformation QuestionSolutionInformation;
    }
}
