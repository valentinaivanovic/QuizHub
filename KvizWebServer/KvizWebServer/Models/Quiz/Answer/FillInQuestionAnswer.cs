using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quiz.Details;

namespace KvizWebServer.Models.Quiz.Answer
{
    public class FillInQuestionAnswer : AnswerBase
    {
        public int FillInQuestionDetailsID { get; set; }

        public FillInQuestionDetails FillInQuestionDetails { get; set; }
    }
}
