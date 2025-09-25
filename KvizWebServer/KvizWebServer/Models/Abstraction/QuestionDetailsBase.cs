using KvizWebServer.Models.Quiz;

namespace KvizWebServer.Models.Abstraction
{
    public abstract class QuestionDetailsBase
    {
        public int QuestionDetailsID { get; set; }

        public QuestionInformation QuestionInformation { get; set; }

        public int QuestionInformationID { get; set; }
    }
}
