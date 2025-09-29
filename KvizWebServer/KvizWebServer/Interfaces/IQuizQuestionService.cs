using KvizWebServer.DTO.QuizQuestion.Request;
using KvizWebServer.DTO.QuizQuestion.Response;
using KvizWebServer.Interfaces;
using System.Collections.Generic;

namespace KvizWebServer.Interfaces
{
    public interface IQuizQuestionService
    {
        QuizQuestionDTO GetQuestion(int id);

        QuizQuestionDTO GetQuestionAnswers(int id);

        List<QuizQuestionDTO> GetQuestionsForQuiz(int id);

        List<QuizQuestionDTO> GetQuestionsWithAnswersForQuiz(int id);

        void DeleteQuestion(int id, IQuizService _quizService);

        QuizQuestionDTO CreateQuestion(CreateQuestionDTO questionDTO, int id);

        QuizQuestionDTO UpdateQuestion(UpdateQuestionDTO updateQuestionDTO, int id, IQuizService _quizService);
    }
}
