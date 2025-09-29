using KvizWebServer.DTO;
using KvizWebServer.DTO.Quiz.Request;
using KvizWebServer.DTO.Quiz.Response;
using KvizWebServer.Enums;
using KvizWebServer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace QuizWebServer.Controllers
{
    [Route("api/quizzes")]
    [ApiController]
    public class QuizController : ControllerBase
    {
        private readonly IQuizService _quizService;

        public QuizController(IQuizService quizService)
        {
            _quizService = quizService;
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        public IActionResult CreateQuiz([FromBody] CreateQuizDTO createQuizDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            QuizDTO response = _quizService.CreateQuiz(createQuizDTO);

            return Ok(response);
        }

        [HttpPatch("{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult UpdateQuiz([FromBody] UpdateQuizDTO updateQuizDTO, int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            QuizDTO response = _quizService.UpdateQuiz(updateQuizDTO, id);

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult DeleteQuiz(int id)
        {
            _quizService.DeleteQuiz(id);

            return Ok();
        }

        [HttpGet("{id}")]
        [Authorize]
        public IActionResult GetQuiz(int id)
        {
            QuizDTO response = _quizService.GetQuizById(id);

            return Ok(response);
        }

        [HttpGet]
        [Authorize]
        public IActionResult GetQuizzes([FromQuery] PagingDTO paging)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            int numOfQuizzes = 0;
            List<QuizDTO> response;

            if (!string.IsNullOrEmpty(paging.Keyword))
            {
                (response, numOfQuizzes) = _quizService.GetAllQuizByKeyword(paging.Keyword, paging.Offset, paging.Limit);
            }
            else if (paging.CategoryId != null)
            {
                (response, numOfQuizzes) = _quizService.GetAllQuizByCategory((int)paging.CategoryId, paging.Offset, paging.Limit);
            }
            else if (paging.DifficultyLevel != null)
            {
                (response, numOfQuizzes) = _quizService.GetAllQuizByDifficultyLevel((QuizDifficultyLevel)paging.DifficultyLevel, paging.Offset, paging.Limit);
            }
            else
            {
                (response, numOfQuizzes) = _quizService.GetAllQuiz(paging.Offset, paging.Limit);
            }

            return Ok(new { NumberOfQuizzes = numOfQuizzes, Quizzes = response });
        }
    }
}