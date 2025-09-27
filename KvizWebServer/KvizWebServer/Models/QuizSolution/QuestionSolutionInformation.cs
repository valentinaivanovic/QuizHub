using KvizWebServer.Enums;
using KvizWebServer.Models.Quizzes;
using KvizWebServer.Models.QuizSolution;

namespace KvizWebServer.Models.QuizSolution
{
    public class QuestionSolutionInformation
    {
        public int QuestionSolutionInformationID { get; set; }

        public QuizQuestionType QuestionSolutionType { get; set; }

        public int QuizSolutionAttemptInformationID { get; set; }
        public QuizSolutionAttempt QuizSolutionAttemptInformation { get; set; }

        public int QuestionInformationID { get; set; }
        public QuestionInformation QuestionInformation { get; set; }
    }
}
