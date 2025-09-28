using KvizWebServer.ValidationAttributes;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KvizWebServer.DTO.QuizSolutionAttempt.Request
{
    public class SolveQuestionDTO
    {
        [Required]
        public int QuestionID { get; set; }

        public bool? TrueFalseUserAnswer { get; set; }

        public string SingleUserAnswer { get; set; }

        [ValidateStringList(3, 100)]
        [MaxLength(4)]
        public List<string> MultipleUserAnswers { get; set; }
    }
}
