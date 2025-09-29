using KvizWebServer.DTO.QuestionCategory.Request;
using KvizWebServer.DTO.QuestionCategory.Response;
using KvizWebServer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace KvizWebServer.Controllers
{
    [Route("api/categories")]
    [ApiController]
    public class QuestionCategoryController : ControllerBase
    {
        private readonly IQuestionCategoryService _questionCategoryService;

        public QuestionCategoryController(IQuestionCategoryService questionCategoryService)
        {
            _questionCategoryService = questionCategoryService;
        }

        [HttpGet("{id}")]
        [Authorize]
        public IActionResult GetQuestionCategory(int id)
        {
            QuestionCategoryDTO response = _questionCategoryService.GetQuestionCategory(id);

            return Ok(response);
        }

        [HttpGet]
        [Authorize]
        public IActionResult GetQuestionCategories()
        {
            List<QuestionCategoryDTO> response = _questionCategoryService.GetAllQuestionCategories();

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult DeleteQuestionCategory(int id)
        {
            _questionCategoryService.DeleteQuestionCategory(id);

            return NoContent();
        }

        [HttpPatch("{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult UpdateQuestionCategory([FromBody] UpdateQuestionCategoryDTO dto, int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            QuestionCategoryDTO response = _questionCategoryService.UpdateQuestionCategory(id, dto);

            return Ok(response);
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        public IActionResult CreateQuestionCategory([FromBody] CreateQuestionCategoryDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            QuestionCategoryDTO response = _questionCategoryService.CreateQuestionCategory(dto);

            return Ok(response);
        }
    }
}
