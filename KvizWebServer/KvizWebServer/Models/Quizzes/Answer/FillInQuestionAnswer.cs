using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quizzes.Details;

namespace KvizWebServer.Models.Quizzes.Answer
{
    public class FillInQuestionAnswer : AnswerBase
    {
        public int FillInQuestionDetailsID { get; set; }

        public FillInQuestionDetails FillInQuestionDetails { get; set; }
    }
}
