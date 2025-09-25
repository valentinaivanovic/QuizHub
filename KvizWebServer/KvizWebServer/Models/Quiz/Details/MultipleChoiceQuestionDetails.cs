using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quiz.Answer;

namespace KvizWebServer.Models.Quiz.Details
{
    public class MultipleChoiceQuestionDetails : QuestionDetailsBase
    {
        public List<MultipleChoiceQuestionAnswer> Answers { get; set; }
    }
}
