using KvizWebServer.DTO.Quiz.Answer.Response;
using KvizWebServer.Enums;
using System.Collections.Generic;

namespace KvizWebServer.DTO.QuizSolutionAttempt.Response
{
    public class QuestionSolutionDTO
    {
        public int QuestionSolutionID { get; set; }

        public int QuestionID { get; set; }

        public QuizQuestionType QuestionType { get; set; }

        public string CategoryName { get; set; }

        public string QuestionText { get; set; }

        public List<SimplifiedAnswerDTO> Answers { get; set; }

        public List<string> UserAnswers { get; set; }
    }
}
