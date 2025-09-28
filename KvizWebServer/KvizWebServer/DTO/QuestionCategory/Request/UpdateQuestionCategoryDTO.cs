using System.ComponentModel.DataAnnotations;

namespace KvizWebServer.DTO.QuestionCategory.Request
{
    public class UpdateQuestionCategoryDTO
    {
        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        public string Name { get; set; }
    }
}
