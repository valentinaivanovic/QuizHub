using KvizWebServer.Enums;
using QuizWebServer.Models.QuizSolution;

namespace KvizWebServer.Models.Quiz
{
    public class Quiz
    {
        public int QuizID { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public QuizDifficultyLevel DifficultyLevel { get; set; }

        public TimeSpan TimeLimit { get; set; }

        public bool Available { get; set; }

        public DateTime CreationDate { get; set; }

        public List<QuestionInformation> QuestionInformations { get; set; }

        public List<QuizSolutionAttempt> QuizSolutionAttempts { get; set; }
    }
}
