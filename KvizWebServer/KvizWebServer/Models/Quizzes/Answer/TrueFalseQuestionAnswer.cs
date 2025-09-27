using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quizzes.Details;

namespace KvizWebServer.Models.Quizzes.Answer
{
    public class TrueFalseQuestionAnswer : AnswerBase
    {
        public TrueFalseQuestionDetails TrueFalseQuestionDetails { get; set; }

        public int TrueFalseQuestionDetailsID { get; set; }
    }
}
