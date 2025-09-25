using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quiz.Answer;

namespace KvizWebServer.Models.Quiz.Details
{
    public class FillInQuestionDetails : QuestionDetailsBase
    {
        public FillInQuestionAnswer CorrectAnswer { get; set; }
    }
}
