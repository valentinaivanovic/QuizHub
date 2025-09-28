namespace KvizWebServer.DTO.QuizSolutionAttempt.Response
{
    public class QuizSolutionAttemptResultDTO
    {
        public int QuizSolutionAttemptID { get; set; }

        //values that are "global for attempts
        public QuizSolutionAttemptInfoDTO Information { get; set; }

        //values that are attempt specific
        public QuizSolutionAttemptDTO QuizSolutionAttempt { get; set; }
    }
}
