using KvizWebServer.DTO.QuestionCategory.Request;
using KvizWebServer.DTO.QuestionCategory.Response;
using System.Collections.Generic;

namespace KvizWebServer.Interfaces
{
    public interface IQuestionCategoryService
    {
        List<QuestionCategoryDTO> GetAllQuestionCategories();

        QuestionCategoryDTO GetQuestionCategory(int id);

        QuestionCategoryDTO CreateQuestionCategory(CreateQuestionCategoryDTO createDto);

        QuestionCategoryDTO UpdateQuestionCategory(int id, UpdateQuestionCategoryDTO updateDto);

        void DeleteQuestionCategory(int id);
    }
}
