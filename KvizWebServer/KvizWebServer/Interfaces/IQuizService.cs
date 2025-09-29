using KvizWebServer.DTO.Quiz.Request;
using KvizWebServer.DTO.Quiz.Response;
using KvizWebServer.Enums;
using System.Collections.Generic;

namespace KvizWebServer.Interfaces
{
    public interface IQuizService
    {
        void DeleteQuiz(int id);

        QuizDTO GetQuizById(int id);

        (List<QuizDTO>, int) GetAllQuizByKeyword(string keyword, int offset, int limit);

        (List<QuizDTO>, int) GetAllQuizByCategory(int categoryID, int offset, int limit);

        (List<QuizDTO>, int) GetAllQuizByDifficultyLevel(QuizDifficultyLevel difficultyLevel, int offset, int limit);

        (List<QuizDTO>, int) GetAllQuiz(int offset, int limit);

        void CleanUpQuizIfEmpty(int id);

        bool QuizGotSolveAttempts(int id);

        QuizDTO CreateQuiz(CreateQuizDTO createQuizDTO);

        QuizDTO UpdateQuiz(UpdateQuizDTO updateQuizDTO, int id);
    }
}
