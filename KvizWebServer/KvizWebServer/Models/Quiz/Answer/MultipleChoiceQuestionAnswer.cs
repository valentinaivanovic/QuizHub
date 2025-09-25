using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quiz.Details;

namespace KvizWebServer.Models.Quiz.Answer
{
    public class MultipleChoiceQuestionAnswer : AnswerBase
    {
        public int MultipleChoiceQuestionDetailsID { get; set; }

        public MultipleChoiceQuestionDetails MultipleChoiceQuestionDetails { get; set; }
    }
}
