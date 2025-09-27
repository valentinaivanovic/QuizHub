using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quizzes.Answer;

namespace KvizWebServer.Models.Quizzes.Details
{
    public class FillInQuestionDetails : QuestionDetailsBase
    {
        public FillInQuestionAnswer CorrectAnswer { get; set; }
    }
}
