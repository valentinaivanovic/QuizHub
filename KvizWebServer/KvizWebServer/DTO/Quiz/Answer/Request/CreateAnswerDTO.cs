using System.ComponentModel.DataAnnotations;

namespace KvizWebServer.DTO.Answer.Request
{
    public class CreateAnswerDTO
    {
        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        public string AnswerText { get; set; }

        [Required]
        public bool IsCorrect { get; set; }
    }
}