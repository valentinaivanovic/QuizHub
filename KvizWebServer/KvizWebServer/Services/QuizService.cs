using AutoMapper;
using KvizWebServer.DTO.Quiz.Request;
using KvizWebServer.DTO.Quiz.Response;
using KvizWebServer.DTO.QuizQuestion.Request;
using KvizWebServer.Enums;
using KvizWebServer.Exceptions;
using KvizWebServer.Infrastructure;
using KvizWebServer.Interfaces;
using KvizWebServer.Models.Quizzes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KvizWebServer.Services
{
    public class QuizService : IQuizService
    {
        private readonly IMapper _mapper;
        private readonly QuizHubDbContext _dbContext;
        private readonly IQuizQuestionService _quizQuestionService;

        public QuizService(IMapper mapper, QuizHubDbContext dbContext, IQuizQuestionService quizQuestionService)
        {
            _mapper = mapper;
            _dbContext = dbContext;
            _quizQuestionService = quizQuestionService;
        }

        public QuizDTO UpdateQuiz(UpdateQuizDTO updateQuizDTO, int id)
        {
            Quiz quiz = _dbContext.Quizzes.Include(q => q.QuestionInformations)
                                          .Include(q => q.QuizSolutionAttempts)
                                          .FirstOrDefault(q => q.QuizID == id);

            if (quiz == null)
            {
                throw new NotFoundException("Quiz", id.ToString());
            }

            if (quiz.QuizSolutionAttempts != null && quiz.QuizSolutionAttempts.Count() > 0)
            {
                throw new EntityIsReferencedException("Quiz", id.ToString());
            }

            if (quiz == null)
            {
                throw new NotFoundException("Quiz", id);
            }

            _mapper.Map(updateQuizDTO, quiz);

            int result = _dbContext.SaveChanges();

            if (result > 0)
            {
                QuizDTO quizDTO = _mapper.Map<QuizDTO>(quiz);

                return quizDTO;
            }
            else
            {
                throw new DataNotSavedException("Quiz", id.ToString());
            }
        }

        public QuizDTO CreateQuiz(CreateQuizDTO createQuizDTO)
        {
            Quiz quiz = _mapper.Map<Quiz>(createQuizDTO);

            quiz.CreationDate = DateTime.Now;

            _dbContext.Add(quiz);

            int result = _dbContext.SaveChanges();

            if (result <= 0)
            {
                throw new DataNotSavedException("Quiz", quiz.Title);
            }

            try
            {
                foreach (CreateQuestionDTO createQuestionDTO in createQuizDTO.Questions)
                {
                    _quizQuestionService.CreateQuestion(createQuestionDTO, quiz.QuizID);
                }
            }
            catch
            {
                DeleteQuiz(quiz.QuizID);
            }

            Quiz resultQuiz = _dbContext.Quizzes.Include(x => x.QuestionInformations).FirstOrDefault(x => x.QuizID == quiz.QuizID);

            QuizDTO quizDTO = _mapper.Map<QuizDTO>(resultQuiz);

            return quizDTO;
        }

        public void DeleteQuiz(int id)
        {
            Quiz quiz = _dbContext.Quizzes.Include(x => x.QuizSolutionAttempts)
                                          .Include(x => x.QuestionInformations)
                                          .FirstOrDefault(x => x.QuizID == id);

            if (quiz == null)
            {
                throw new NotFoundException("Quiz", id.ToString());
            }

            if (quiz.QuizSolutionAttempts != null && quiz.QuizSolutionAttempts.Count() > 0)
            {
                throw new EntityIsReferencedException("Quiz", id.ToString());
            }

            if (quiz == null)
            {
                throw new NotFoundException("Quiz", id);
            }

            _dbContext.Quizzes.Remove(quiz);

            int result = _dbContext.SaveChanges();

            if (result <= 0)
            {
                throw new DataNotDeletedException("Quiz", id.ToString());
            }

        }

        public List<QuizDTO> GetAvailableQuiz(int offset, int limit)
        {
            List<Quiz> quizzes = _dbContext.Quizzes.Where(q => q.Available)
                                                   .OrderByDescending(q => q.CreationDate)
                                                   .Include(q => q.QuestionInformations)
                                                   .Include(q => q.QuizSolutionAttempts)
                                                   .Skip(offset)
                                                   .Take(limit)
                                                   .ToList();

            List<QuizDTO> quizDTOs = _mapper.Map<List<QuizDTO>>(quizzes);

            foreach (QuizDTO quizDTO in quizDTOs)
            {
                var quiz = quizzes.First(c => c.QuizID == quizDTO.QuizID);

                if (quiz.QuizSolutionAttempts != null && quiz.QuizSolutionAttempts.Count > 0)
                {
                    quizDTO.Modifiable = false;
                }
                else
                {
                    quizDTO.Modifiable = true;
                }
            }

            return quizDTOs;
        }

        public (List<QuizDTO>, int) GetAllQuiz(int offset, int limit)
        {
            int totalCount = _dbContext.Quizzes.Count();

            List<Quiz> quizzes = _dbContext.Quizzes.OrderByDescending(q => q.CreationDate)
                                                   .Include(q => q.QuestionInformations)
                                                   .Include(q => q.QuizSolutionAttempts)
                                                   .Skip(offset)
                                                   .Take(limit)
                                                   .ToList();

            List<QuizDTO> quizDTOs = _mapper.Map<List<QuizDTO>>(quizzes);


            foreach (QuizDTO quizDTO in quizDTOs)
            {
                var quiz = quizzes.First(c => c.QuizID == quizDTO.QuizID);

                if (quiz.QuizSolutionAttempts != null && quiz.QuizSolutionAttempts.Count > 0)
                {
                    quizDTO.Modifiable = false;
                }
                else
                {
                    quizDTO.Modifiable = true;
                }
            }

            return (quizDTOs, totalCount);
        }

        public QuizDTO GetQuizById(int id)
        {
            Quiz quiz = _dbContext.Quizzes.Include(q => q.QuestionInformations)
                                          .Include(q => q.QuizSolutionAttempts)
                                          .FirstOrDefault(q => q.QuizID == id);

            if (quiz == null)
            {
                throw new NotFoundException("Quiz", id);
            }

            QuizDTO quizDTO = _mapper.Map<QuizDTO>(quiz);

            if (quiz.QuestionInformations != null && quiz.QuestionInformations.Count > 0)
            {
                quizDTO.Modifiable = false;
            }
            else
            {
                quizDTO.Modifiable = true;
            }

            return quizDTO;
        }

        public void CleanUpQuizIfEmpty(int id)
        {
            Quiz quiz = _dbContext.Quizzes.Include(q => q.QuestionInformations)
                                          .FirstOrDefault(q => q.QuizID == id);

            if (quiz != null && !quiz.QuestionInformations.Any())
            {
                _dbContext.Quizzes.Remove(quiz);
                int result = _dbContext.SaveChanges();

                if (result <= 0)
                {
                    throw new DataNotDeletedException("Quiz", id.ToString());
                }
            }
        }

        public (List<QuizDTO>, int) GetAllQuizByCategory(int categoryID, int offset, int limit)
        {

            int totalCount = _dbContext.Quizzes.Where(q => q.QuestionInformations.Any(question =>
                                                        question.QuestionCategory != null &&
                                                        question.QuestionCategory.CategoryID == categoryID))
                                               .Count();

            List<Quiz> quizzes = _dbContext.Quizzes.OrderByDescending(q => q.CreationDate)
                                                   .Where(q => q.QuestionInformations.Any(question =>
                                                        question.QuestionCategory != null &&
                                                        question.QuestionCategory.CategoryID == categoryID))
                                                   .Skip(offset)
                                                   .Take(limit)
                                                   .Include(q => q.QuestionInformations)
                                                   .Include(q => q.QuizSolutionAttempts)
                                                   .ToList();

            List<QuizDTO> quizDTOs = _mapper.Map<List<QuizDTO>>(quizzes);

            foreach (QuizDTO quizDTO in quizDTOs)
            {
                var quiz = quizzes.First(c => c.QuizID == quizDTO.QuizID);

                if (quiz.QuizSolutionAttempts != null && quiz.QuizSolutionAttempts.Count > 0)
                {
                    quizDTO.Modifiable = false;
                }
                else
                {
                    quizDTO.Modifiable = true;
                }
            }

            return (quizDTOs, totalCount);
        }

        public (List<QuizDTO>, int) GetAllQuizByDifficultyLevel(QuizDifficultyLevel difficultyLevel, int offset, int limit)
        {
            int totalCount = _dbContext.Quizzes.Where(q => q.DifficultyLevel == difficultyLevel)
                                                   .Skip(offset)
                                                   .Take(limit)
                                                   .Count();

            List<Quiz> quizzes = _dbContext.Quizzes.OrderByDescending(q => q.CreationDate)
                                                   .Where(q => q.DifficultyLevel == difficultyLevel)
                                                   .Skip(offset)
                                                   .Take(limit)
                                                   .Include(q => q.QuestionInformations)
                                                   .Include(q => q.QuizSolutionAttempts)
                                                   .ToList();

            List<QuizDTO> quizDTOs = _mapper.Map<List<QuizDTO>>(quizzes);

            foreach (QuizDTO quizDTO in quizDTOs)
            {
                var quiz = quizzes.First(c => c.QuizID == quizDTO.QuizID);

                if (quiz.QuizSolutionAttempts != null && quiz.QuizSolutionAttempts.Count > 0)
                {
                    quizDTO.Modifiable = false;
                }
                else
                {
                    quizDTO.Modifiable = true;
                }
            }

            return (quizDTOs, totalCount);
        }

        public (List<QuizDTO>, int) GetAllQuizByKeyword(string keyword, int offset, int limit)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllQuiz(offset, limit);

            int totalCount = _dbContext.Quizzes.Where(q => q.Title.ToLower().Contains(keyword) ||
                                                        q.Description.ToLower().Contains(keyword) ||
                                                        q.QuestionInformations.Any(question => question.Text.ToLower().Contains(keyword) || (question.QuestionCategory != null && question.QuestionCategory.Name.ToLower().Contains(keyword))))
                                               .Count();


            keyword = keyword.ToLower();
            List<Quiz> quizzes = _dbContext.Quizzes.OrderByDescending(q => q.CreationDate)
                                                    .Where(q => q.Title.ToLower().Contains(keyword) ||
                                                        q.Description.ToLower().Contains(keyword) ||
                                                        q.QuestionInformations.Any(question => question.Text.ToLower().Contains(keyword) || (question.QuestionCategory != null && question.QuestionCategory.Name.ToLower().Contains(keyword))))
                                                    .Skip(offset)
                                                    .Take(limit)
                                                    .Include(q => q.QuestionInformations)
                                                    .Include(q => q.QuizSolutionAttempts)
                                                    .ToList();

            List<QuizDTO> quizDTOs = _mapper.Map<List<QuizDTO>>(quizzes);

            foreach (QuizDTO quizDTO in quizDTOs)
            {
                var quiz = quizzes.First(c => c.QuizID == quizDTO.QuizID);

                if (quiz.QuizSolutionAttempts != null && quiz.QuizSolutionAttempts.Count > 0)
                {
                    quizDTO.Modifiable = false;
                }
                else
                {
                    quizDTO.Modifiable = true;
                }
            }

            return (quizDTOs, totalCount);
        }

        public bool QuizGotSolveAttempts(int id)
        {
            Quiz quiz = _dbContext.Quizzes.Include(q => q.QuizSolutionAttempts)
                                          .FirstOrDefault(q => q.QuizID == id);

            if (quiz == null)
            {
                throw new NotFoundException("Quiz", id.ToString());
            }

            if (quiz.QuizSolutionAttempts != null && quiz.QuizSolutionAttempts.Count() > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}