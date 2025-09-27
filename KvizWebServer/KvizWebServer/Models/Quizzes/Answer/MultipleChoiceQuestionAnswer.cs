using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quizzes.Details;

namespace KvizWebServer.Models.Quizzes.Answer
{
    public class MultipleChoiceQuestionAnswer : AnswerBase
    {
        public int MultipleChoiceQuestionDetailsID { get; set; }

        public MultipleChoiceQuestionDetails MultipleChoiceQuestionDetails { get; set; }
    }
}
