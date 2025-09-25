using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quiz.Answer;

namespace KvizWebServer.Models.Quiz.Details
{
    public class SingleChoiceQuestionDetails : QuestionDetailsBase
    {
        public List<SingleChoiceQuestionAnswer> Answers { get; set; }
    }
}
