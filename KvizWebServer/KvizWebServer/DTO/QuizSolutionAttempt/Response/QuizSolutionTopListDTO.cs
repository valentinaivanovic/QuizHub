using System.Collections.Generic;

namespace KvizWebServer.DTO.QuizSolutionAttempt.Response
{
    public class QuizSolutionTopListDTO
    {
        public int CurrentPosition { get; set; }

        public List<QuizSolutionTopListElement> TopList { get; set; }
    }
}
