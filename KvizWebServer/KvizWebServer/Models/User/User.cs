using QuizWebServer.Models.QuizSolution;
using System.Collections.Generic;

namespace QuizWebServer.Models.User
{
    public class User
    {
        public string Username { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public string Image { get; set; }

        public List<QuizSolutionAttempt> QuizSolutionAttempts { get; set; }
    }
}
