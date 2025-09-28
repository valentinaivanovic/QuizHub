namespace KvizWebServer.DTO.Answer.Response
{
    public class AnswerDTO
    {
        public int AnswerID { get; set; }

        public string AnswerText { get; set; }

        public bool? IsCorrect { get; set; }
    }
}