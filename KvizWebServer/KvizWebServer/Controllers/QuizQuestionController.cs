using KvizWebServer.DTO.QuizQuestion.Request;
using KvizWebServer.DTO.QuizQuestion.Response;
using KvizWebServer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace KvizWebServer.Controllers
{
    [Route("api/quizzes")]
    [ApiController]
    public class QuizQuestionController : ControllerBase
    {
        private readonly IQuizService _quizService;
        private readonly IQuizQuestionService _quizQuestionSerivce;

        public QuizQuestionController(IQuizService quizService, IQuizQuestionService quizQuestionSerivce)
        {
            _quizService = quizService;
            _quizQuestionSerivce = quizQuestionSerivce;
        }

        [HttpGet("questions/{id}")]
        [Authorize]
        public IActionResult GetQuestion(int id)
        {
            QuizQuestionDTO response = _quizQuestionSerivce.GetQuestion(id);

            return Ok(response);
        }

        [HttpGet("questions/{id}/answers")]
        [Authorize(Roles = "admin")]
        public IActionResult GetQuestionAnswers(int id)
        {
            QuizQuestionDTO response = _quizQuestionSerivce.GetQuestionAnswers(id);

            return Ok(response);
        }

        [HttpGet("{id}/questions")]
        [Authorize]
        public IActionResult GetQuestionsForQuiz(int id)
        {
            List<QuizQuestionDTO> response = _quizQuestionSerivce.GetQuestionsForQuiz(id);

            return Ok(response);
        }

        [HttpGet("{id}/questions/answers")]
        [Authorize(Roles = "admin")]
        public IActionResult GetQuestionsAnswersForQuiz(int id)
        {
            List<QuizQuestionDTO> response = _quizQuestionSerivce.GetQuestionsWithAnswersForQuiz(id);

            return Ok(response);
        }

        [HttpDelete("questions/{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult DeleteQuesiton(int id)
        {
            _quizQuestionSerivce.DeleteQuestion(id, _quizService);

            return Ok();
        }

        [HttpPost("{id}/questions")]
        [Authorize(Roles = "admin")]
        public IActionResult CreateQuestion([FromBody] CreateQuestionDTO createQuestionDTO, int id)
        {
            QuizQuestionDTO response = _quizQuestionSerivce.CreateQuestion(createQuestionDTO, id);

            return Ok(response);
        }

        [HttpPatch("{id}/questions")]
        [Authorize(Roles = "admin")]
        public IActionResult UpdateQuestion([FromBody] UpdateQuestionDTO updateQuestionDTO, int id)
        {
            QuizQuestionDTO response = _quizQuestionSerivce.UpdateQuestion(updateQuestionDTO, id, _quizService);

            return Ok(response);
        }
    }
}
