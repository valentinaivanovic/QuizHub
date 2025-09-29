using KvizWebServer.DTO.QuizSolutionAttempt.Request;
using KvizWebServer.DTO.QuizSolutionAttempt.Response;
using KvizWebServer.Exceptions;
using KvizWebServer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace KvizWebServer.Controllers
{
    [Route("api")]
    [ApiController]
    public class QuizSolutionController : ControllerBase
    {
        private readonly IQuizSolutionService _quizSolutionService;

        public QuizSolutionController(IQuizSolutionService quizSolutionService)
        {
            _quizSolutionService = quizSolutionService;
        }

        [HttpPost("quizzes/{quizID}/solution")]
        [Authorize]
        public IActionResult SolveQuiz(int quizID, [FromBody] SolveQuizDTO SolveQuizDTO)
        {
            string username = User?.Identity?.Name;

            QuizSolutionAttemptResultDTO response = _quizSolutionService.SolveQuiz(username, quizID, SolveQuizDTO);

            return Ok(response);
        }

        [HttpGet("questions/{id}/solution")]
        [Authorize]
        public IActionResult GetQuestionSolution(int id)
        {
            string name = User?.Identity?.Name;

            if (!User.IsInRole("admin"))
            {
                _quizSolutionService.QuestionSolutionIsByUsername(name, id);
            }

            QuestionSolutionDTO response = _quizSolutionService.GetQuestionSolution(id);

            return Ok(response);
        }

        [HttpGet("quizzes/{id}/solution")]
        [Authorize]
        public IActionResult GetQuizSolutionAttempt(int id)
        {
            string name = User?.Identity?.Name;

            if (!User.IsInRole("admin"))
            {
                _quizSolutionService.QuizSolutionIsByUsername(name, id);
            }

            QuizSolutionAttemptResultDTO response = _quizSolutionService.GetQuizSolutionAttempt(id);

            return Ok(response);
        }

        [HttpGet("users/{username}/solutions")]
        [Authorize]
        public IActionResult GetQuizSolutionsForUser(string username)
        {
            string name = User?.Identity?.Name;

            if (name != username && (!User.IsInRole("admin")))
                throw new UnauthorizedException("Not authorized for accessing the solutions for this user");

            List<QuizSolutionAttemptsDTO> response = _quizSolutionService.GetSolveAttemptsForUser(username);

            return Ok(response);
        }

        [HttpGet("quizzes/{quizID}/top-solutions")]
        [Authorize]
        public IActionResult GetTopListForQuizSolutions(int quizID, DateTime? startTime = null)
        {
            DateTime date = startTime != null ? (DateTime)startTime : DateTime.MinValue;

            string username = User?.Identity?.Name;

            QuizSolutionTopListDTO response = _quizSolutionService.GetTopListForQuiz(username, quizID, date);

            return Ok(response);
        }

        [HttpGet("quizzes/ranglist")]
        [Authorize]
        public IActionResult GetGlobalRangList()
        {
            string username = User?.Identity?.Name;

            QuizSolutionTopListDTO response = _quizSolutionService.GetGlobalTopList(username);

            return Ok(response);
        }
    }
}