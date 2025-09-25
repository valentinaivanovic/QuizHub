using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quiz.Answer;

namespace KvizWebServer.Models.Quiz.Details
{
    public class TrueFalseQuestionDetails : QuestionDetailsBase
    {
        public TrueFalseQuestionAnswer CorrectAnswer { get; set; }
    }
}
