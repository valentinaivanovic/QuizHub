using KvizWebServer.Models.Quizzes;
using KvizWebServer.Models.QuizSolution;
using System;
using System.Collections.Generic;

namespace KvizWebServer.Models.QuizSolution
{
    public class QuizSolutionAttempt
    {
        public int QuizSolutionAttemptID { get; set; }

        public int NumberOfCorrectAnswers { get; set; }

        public int NumberOfAllAnswers { get; set; }

        public int NumberOfBadAnswers { get; set; }

        public double ScorePoints { get; set; }

        public double ScorePercentage { get; set; }

        public DateTime AttemptDate { get; set; }

        public TimeSpan Duration { get; set; }

        public List<QuestionSolutionInformation> QuestionSolutionInformations { get; set; }

        public string Username { get; set; }
        public User.User User { get; set; }

        public int QuizId { get; set; }
        public Quiz Quiz { get; set; }
    }
}
