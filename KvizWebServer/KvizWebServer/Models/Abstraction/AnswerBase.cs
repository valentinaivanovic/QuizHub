namespace KvizWebServer.Models.Abstraction
{
    public abstract class AnswerBase
    {
        public int AnswerID { get; set; }

        public string AnswerText { get; set; }

        public bool IsCorrect { get; set; }
    }
}
