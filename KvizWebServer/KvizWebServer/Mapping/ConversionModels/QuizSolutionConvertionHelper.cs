using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.QuizSolution;
using KvizWebServer.Models.Quizzes;
using KvizWebServer.Models.User;
using System.Collections.Generic;

namespace KvizWebServer.Mapping.ConversionModels
{
    public class QuizSolutionConvertionHelper
    {
        //in
        public User User { get; set; }
        //in
        public Quiz Quiz { get; set; }
        //out
        public QuizSolutionAttempt QuizSolutionAttempt { get; set; }
        //in
        public List<QuestionDetailsBase> QuestionDetails { get; set; }
        //out
        public List<QuestionSolutionDetailsBase> QuestionsSolutionDetailsBases { get; set; }
    }
}