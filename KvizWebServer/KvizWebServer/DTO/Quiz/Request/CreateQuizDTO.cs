using KvizWebServer.DTO.QuizQuestion.Request;
using KvizWebServer.Enums;
using KvizWebServer.SerializationConverter;
using KvizWebServer.ValidationAttributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace KvizWebServer.DTO.Quiz.Request
{
    public class CreateQuizDTO
    {
        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        public string Title { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        public string Description { get; set; }

        [Required]
        [EnumValueValidation(typeof(QuizDifficultyLevel))]
        public QuizDifficultyLevel DifficultyLevel { get; set; }

        [Required]
        [MinTimeSpan(0, 1, 0)]
        [JsonConverter(typeof(JsonStringTimeSpanConverter))]
        public TimeSpan TimeLimit { get; set; }

        [Required]
        [MinLength(1)]
        public List<CreateQuestionDTO> Questions { get; set; }
    }
}
