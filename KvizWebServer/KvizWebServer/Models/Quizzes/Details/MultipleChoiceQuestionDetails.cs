using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quizzes.Answer;
using System.Collections.Generic;

namespace KvizWebServer.Models.Quizzes.Details
{
    public class MultipleChoiceQuestionDetails : QuestionDetailsBase
    {
        public List<MultipleChoiceQuestionAnswer> Answers { get; set; }
    }
}
