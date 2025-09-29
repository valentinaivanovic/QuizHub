using KvizWebServer.Enums;
using KvizWebServer.SerializationConverter;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace KvizWebServer.DTO.Quiz.Response
{
    public class QuizDTO
    {
        public int QuizID { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public QuizDifficultyLevel DifficultyLevel { get; set; }

        public bool Modifiable { get; set; }

        [JsonConverter(typeof(JsonStringTimeSpanConverter))]
        public TimeSpan TimeLimit { get; set; }

        public bool? Available { get; set; }

        public DateTime CreationDate { get; set; }

        public List<int> QuestionsID { get; set; }
    }
}
