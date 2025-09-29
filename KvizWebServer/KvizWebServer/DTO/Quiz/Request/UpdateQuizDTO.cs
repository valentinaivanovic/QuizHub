using KvizWebServer.Enums;
using KvizWebServer.SerializationConverter;
using KvizWebServer.ValidationAttributes;
using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace KvizWebServer.DTO.Quiz.Request
{
    [AtLeastOnePropertyRequired]
    public class UpdateQuizDTO
    {
        [MinLength(3)]
        [MaxLength(100)]
        public string Title { get; set; }

        [MinLength(3)]
        [MaxLength(100)]
        public string Description { get; set; }

        public QuizDifficultyLevel? DifficultyLevel { get; set; }

        [MinTimeSpan(0, 1, 0)]
        [JsonConverter(typeof(JsonStringTimeSpanConverter))]
        public TimeSpan? TimeLimit { get; set; }

        public bool? Available { get; set; }
    }
}
