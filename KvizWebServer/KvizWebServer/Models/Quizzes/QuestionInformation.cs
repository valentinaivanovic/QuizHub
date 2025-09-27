using KvizWebServer.Enums;

namespace KvizWebServer.Models.Quizzes
{
    public class QuestionInformation
    {
        public int QuestionInformationID { get; set; }

        public string Text { get; set; }

        public int QuestionCategoryID { get; set; }
        public QuestionCategory QuestionCategory { get; set; }

        public QuizQuestionType QuestionDetailsType { get; set; }

        public Quiz Quiz { get; set; }
        public int QuizID { get; set; }
    }
}
