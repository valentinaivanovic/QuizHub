using System.Collections.Generic;

namespace KvizWebServer.DTO.QuizSolutionAttempt.Response
{
    public class QuizSolutionAttemptsDTO
    {
        public QuizSolutionAttemptInfoDTO Information { get; set; }

        public List<double> LastPercentages { get; set; }

        public List<QuizSolutionAttemptDTO> SolutionAttempts { get; set; }
    }
}