using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quizzes.Answer;

namespace KvizWebServer.Models.Quizzes.Details
{
    public class TrueFalseQuestionDetails : QuestionDetailsBase
    {
        public TrueFalseQuestionAnswer CorrectAnswer { get; set; }
    }
}
