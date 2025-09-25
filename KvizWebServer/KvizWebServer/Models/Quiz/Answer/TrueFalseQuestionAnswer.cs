using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quiz.Details;

namespace KvizWebServer.Models.Quiz.Answer
{
    public class TrueFalseQuestionAnswer : AnswerBase
    {
        public TrueFalseQuestionDetails TrueFalseQuestionDetails { get; set; }

        public int TrueFalseQuestionDetailsID { get; set; }
    }
}
