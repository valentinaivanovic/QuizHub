using KvizWebServer.DTO.QuizSolutionAttempt.Request;
using KvizWebServer.SerializationConverter;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace KvizWebServer.DTO.QuizSolutionAttempt.Request
{
    public class SolveQuizDTO
    {
        [JsonConverter(typeof(JsonStringTimeSpanConverter))]
        [Required]
        public TimeSpan Duration { get; set; }

        [Required]
        public List<SolveQuestionDTO> SolvesQuestions { get; set; }
    }
}