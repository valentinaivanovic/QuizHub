using KvizWebServer.DTO.QuizSolutionAttempt.Request;
using KvizWebServer.DTO.QuizSolutionAttempt.Response;
using System;
using System.Collections.Generic;

namespace KvizWebServer.Interfaces
{
    public interface IQuizSolutionService
    {
        QuizSolutionAttemptResultDTO SolveQuiz(string Username, int QuizID, SolveQuizDTO SolveQuizDTO);

        QuestionSolutionDTO GetQuestionSolution(int QuestionSolutionID);

        QuizSolutionTopListDTO GetGlobalTopList(string Username);

        QuizSolutionAttemptResultDTO GetQuizSolutionAttempt(int quizSolutionAttempt);

        List<QuizSolutionAttemptsDTO> GetSolveAttemptsForUser(string Username);

        QuizSolutionTopListDTO GetTopListForQuiz(string Username, int QuizID, DateTime StartTime);

        bool QuestionSolutionIsByUsername(string Username, int questionSolutionID);

        bool QuizSolutionIsByUsername(string Username, int quizSolutionID);
    }
}
