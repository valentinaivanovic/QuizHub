using System;
using System.Collections.Generic;

namespace KvizWebServer.DTO.QuizSolutionAttempt.Response
{

    public class QuizSolutionAttemptDTO
    {
        public int QuizSolutionAttemptID { get; set; }

        public int NumberOfCorrectAnswers { get; set; }

        public int NumberOfAllAnswers { get; set; }

        public int NumberOfBadAnswers { get; set; }

        public double ScorePercentage { get; set; }

        public double ScorePoints { get; set; }

        public DateTime AttemptDate { get; set; }

        public TimeSpan Duration { get; set; }

        public List<int> QuestionSolutions { get; set; }
    }
}