using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quizzes.Details;

namespace KvizWebServer.Models.Quizzes.Answer
{
    public class SingleChoiceQuestionAnswer : AnswerBase
    {
        public int SingleChoiceQuestionDetailsID { get; set; }

        public SingleChoiceQuestionDetails SingleChoiceQuestionDetails { get; set; }
    }
}
