using KvizWebServer.Enums;
using System.ComponentModel.DataAnnotations;

namespace KvizWebServer.DTO
{
    public class PagingDTO
    {
        [Range(0, int.MaxValue)]
        public int Offset { get; set; } = 0;

        [Range(1, int.MaxValue)]
        public int Limit { get; set; } = 10;

        [MinLength(1, ErrorMessage = "Keyword must be at least 1 character.")]
        public string? Keyword { get; set; }

        public QuizDifficultyLevel? DifficultyLevel { get; set; }

        public int? CategoryId { get; set; }
    }
}
