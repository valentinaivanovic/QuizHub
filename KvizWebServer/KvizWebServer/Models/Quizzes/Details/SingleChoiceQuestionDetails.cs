using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quizzes.Answer;
using System.Collections.Generic;

namespace KvizWebServer.Models.Quizzes.Details
{
    public class SingleChoiceQuestionDetails : QuestionDetailsBase
    {
        public List<SingleChoiceQuestionAnswer> Answers { get; set; }
    }
}
