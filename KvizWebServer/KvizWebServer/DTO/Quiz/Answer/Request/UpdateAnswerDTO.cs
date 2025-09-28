using KvizWebServer.ValidationAttributes;
using System.ComponentModel.DataAnnotations;

namespace KvizWebServer.DTO.Answer.Request
{
    [AtLeastOnePropertyRequired]
    public class UpdateAnswerDTO
    {
        public int AnswerID { get; set; }

        [MinLength(3)]
        [MaxLength(100)]
        public string AnswerText { get; set; }

        public bool? IsCorrect { get; set; }
    }
}
