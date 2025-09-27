using System.Collections.Generic;

namespace KvizWebServer.Models.Quizzes
{
    public class QuestionCategory
    {
        public int CategoryID { get; set; }

        public string Name { get; set; }

        public List<QuestionInformation> QuestionInformations { get; set; }
    }
}
