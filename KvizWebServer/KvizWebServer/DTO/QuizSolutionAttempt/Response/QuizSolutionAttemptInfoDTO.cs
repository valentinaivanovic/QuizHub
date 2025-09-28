using KvizWebServer.Enums;

namespace KvizWebServer.DTO.QuizSolutionAttempt.Response
{
    public class QuizSolutionAttemptInfoDTO
    {
        public int QuizID { get; set; }

        public string QuizTitle { get; set; }

        public string QuizDescription { get; set; }

        public QuizDifficultyLevel DifficultyLevel { get; set; }
    }
}
