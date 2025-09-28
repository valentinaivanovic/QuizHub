using KvizWebServer.DTO.Answer.Response;
using KvizWebServer.Enums;
using System.Collections.Generic;

namespace KvizWebServer.DTO.QuizQuestion.Response
{
    public class QuizQuestionDTO
    {
        public int QuestionID { get; set; }

        public QuizQuestionType Type { get; set; }

        public string Text { get; set; }

        public string QuestionCategory { get; set; }

        public List<AnswerDTO> Answers { get; set; }

        public AnswerDTO Answer { get; set; }
    }
}
