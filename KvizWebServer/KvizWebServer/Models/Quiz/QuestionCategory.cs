namespace KvizWebServer.Models.Quiz
{
    public class QuestionCategory
    {
        public int CategoryID { get; set; }

        public string Name { get; set; }

        public List<QuestionInformation> QuestionInformations { get; set; }
    }
}
