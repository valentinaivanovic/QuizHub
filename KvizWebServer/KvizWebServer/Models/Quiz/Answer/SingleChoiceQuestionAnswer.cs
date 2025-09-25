using KvizWebServer.Models.Abstraction;

namespace KvizWebServer.Models.Quiz.Answer
{
    public class SingleChoiceQuestionAnswer : AnswerBase
    {
        public int SingleChoiceQuestionDetailsID { get; set; }

        public SingleChoiceQuestionDetails SingleChoiceQuestionDetails { get; set; }
    }
}
