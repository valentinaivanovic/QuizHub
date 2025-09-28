using System;

namespace KvizWebServer.DTO.QuizSolutionAttempt.Response
{
    public class QuizSolutionTopListElement
    {
        public string UserName { get; set; }

        public double Points { get; set; }

        public DateTime SolutionTime { get; set; }
    }
}