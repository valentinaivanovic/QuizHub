using KvizWebServer.DTO.Answer.Request;
using KvizWebServer.ValidationAttributes;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KvizWebServer.DTO.QuizQuestion.Request
{
    [AtLeastOnePropertyRequired]
    public class UpdateQuestionDTO
    {
        [MinLength(3)]
        [MaxLength(100)]
        public string Text { get; set; }

        public int? QuestionCategoryID { get; set; }

        [ValidateStringList(3, 100)]
        public List<UpdateAnswerDTO> Answers { get; set; }

        public int? AnswerID { get; set; }

        [MinLength(3)]
        [MaxLength(100)]
        public string FillInAnswer { get; set; }

        public bool? TrueFalseAnswer { get; set; }
    }
}
