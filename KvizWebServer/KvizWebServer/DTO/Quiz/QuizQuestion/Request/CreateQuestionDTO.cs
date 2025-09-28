using KvizWebServer.DTO.Answer.Request;
using KvizWebServer.Enums;
using KvizWebServer.ValidationAttributes;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KvizWebServer.DTO.QuizQuestion.Request
{
    [ValidateQuestionCreation]
    public class CreateQuestionDTO
    {
        [Required]
        [EnumValueValidation(typeof(QuizQuestionType))]
        public QuizQuestionType Type { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        public string Text { get; set; }

        [Required]
        public int QuestionCategoryID { get; set; }

        [ValidateStringList(3, 100)]
        [MinLength(4)]
        [MaxLength(4)]
        public List<CreateAnswerDTO> Answers { get; set; }

        public string FillInAnswer { get; set; }

        public bool? TrueFalseAnswer { get; set; }
    }
}