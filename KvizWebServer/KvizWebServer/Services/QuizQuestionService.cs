using AutoMapper;
using KvizWebServer.DTO.QuizQuestion.Request;
using KvizWebServer.DTO.QuizQuestion.Response;
using KvizWebServer.Enums;
using KvizWebServer.Exceptions;
using KvizWebServer.Infrastructure;
using KvizWebServer.Interfaces;
using KvizWebServer.Mapping.ConversionModels;
using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quizzes;
using KvizWebServer.Models.Quizzes.Details;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace QuizWebServer.Services
{
    public class QuizQuestionService : IQuizQuestionService
    {
        private readonly IMapper _mapper;
        private readonly QuizHubDbContext _dbContext;

        public QuizQuestionService(IMapper mapper, QuizHubDbContext dbContext)
        {
            _mapper = mapper;
            _dbContext = dbContext;
        }

        public void DeleteQuestion(int id, IQuizService _quizService)
        {
            QuestionInformation questionInfo = _dbContext.QuestionInformations.Include(q => q.Quiz).FirstOrDefault(q => q.QuestionInformationID == id);

            int quizID = questionInfo.QuizID;

            if (questionInfo == null)
            {
                throw new NotFoundException("Question", id);
            }

            if (_quizService.QuizGotSolveAttempts(questionInfo.QuizID))
            {
                throw new EntityIsReferencedException("Question", questionInfo.QuestionInformationID.ToString());
            }

            _dbContext.QuestionInformations.Remove(questionInfo);

            int result = _dbContext.SaveChanges();

            if (result > 0)
            {
                _quizService.CleanUpQuizIfEmpty(quizID);
                return;
            }
            else
            {
                throw new DataNotDeletedException("Question", id.ToString());
            }
        }

        public QuizQuestionDTO GetQuestion(int id)
        {
            QuestionInformation questionInfo = _dbContext.QuestionInformations.Include(q => q.Quiz)
                                                                              .Include(x => x.QuestionCategory)
                                                                              .FirstOrDefault(q => q.QuestionInformationID == id);

            if (questionInfo == null)
            {
                throw new NotFoundException("Question", id);
            }

            QuestionDetailsBase questionDetails = GetDerivedQuestionDetails(id, questionInfo.QuestionDetailsType);

            QuestionConversionHelper helper = new QuestionConversionHelper { Details = questionDetails, Info = questionInfo };

            QuizQuestionDTO result = _mapper.Map<QuizQuestionDTO>(
                helper,
                opts => opts.Items["IncludeDetails"] = false
            );

            return result;
        }

        public QuizQuestionDTO GetQuestionAnswers(int id)
        {
            QuestionInformation questionInfo = _dbContext.QuestionInformations.Include(q => q.Quiz)
                                                                              .Include(x => x.QuestionCategory)
                                                                              .FirstOrDefault(q => q.QuestionInformationID == id);

            if (questionInfo == null)
            {
                throw new NotFoundException("Question", id);
            }

            QuestionDetailsBase questionDetails = GetDerivedQuestionDetails(id, questionInfo.QuestionDetailsType);

            QuestionConversionHelper helper = new QuestionConversionHelper { Details = questionDetails, Info = questionInfo };

            QuizQuestionDTO result = _mapper.Map<QuizQuestionDTO>(
                helper,
                opts => opts.Items["IncludeDetails"] = true
            );

            return result;
        }

        public List<QuizQuestionDTO> GetQuestionsForQuiz(int id)
        {
            Quiz quiz = _dbContext.Quizzes.Include(q => q.QuestionInformations)
                                          .ThenInclude(x => x.QuestionCategory)
                                          .FirstOrDefault(q => q.QuizID == id);

            if (quiz == null)
            {
                throw new NotFoundException("Quiz", id);
            }

            List<QuestionConversionHelper> quizQuestions = new List<QuestionConversionHelper>();

            foreach (QuestionInformation q in quiz.QuestionInformations)
            {
                QuestionDetailsBase quesToAdd = GetDerivedQuestionDetails(q.QuestionInformationID, q.QuestionDetailsType);

                if (quesToAdd != null)
                {
                    quizQuestions.Add(new QuestionConversionHelper
                    {
                        Info = q,
                        Details = quesToAdd
                    });
                }
            }

            List<QuizQuestionDTO> questionsDto = _mapper.Map<List<QuizQuestionDTO>>(quizQuestions, opts =>
            {
                opts.Items["IncludeDetails"] = false;
            });

            return questionsDto;
        }

        public List<QuizQuestionDTO> GetQuestionsWithAnswersForQuiz(int id)
        {
            Quiz quiz = _dbContext.Quizzes.Include(q => q.QuestionInformations)
                                          .ThenInclude(x => x.QuestionCategory)
                                          .FirstOrDefault(q => q.QuizID == id);

            if (quiz == null)
            {
                throw new NotFoundException("Quiz", id);
            }

            List<QuestionConversionHelper> quizQuestions = new List<QuestionConversionHelper>();

            foreach (QuestionInformation q in quiz.QuestionInformations)
            {
                QuestionDetailsBase quesToAdd = GetDerivedQuestionDetails(q.QuestionInformationID, q.QuestionDetailsType);

                if (quesToAdd != null)
                {
                    quizQuestions.Add(new QuestionConversionHelper
                    {
                        Info = q,
                        Details = quesToAdd
                    });
                }
            }

            List<QuizQuestionDTO> questionsDto = _mapper.Map<List<QuizQuestionDTO>>(quizQuestions, opts =>
            {
                opts.Items["IncludeDetails"] = true;
            });

            return questionsDto;
        }

        public QuizQuestionDTO UpdateQuestion(UpdateQuestionDTO updateQuestionDTO, int id, IQuizService _quizService)
        {
            if (updateQuestionDTO.QuestionCategoryID != null)
            {
                bool categoryExists = _dbContext.QuestionCategories.Any(c => c.CategoryID == updateQuestionDTO.QuestionCategoryID);

                if (!categoryExists)
                {
                    throw new NotFoundException("QuestionCategory", id.ToString());
                }
            }

            QuestionInformation questInfo = _dbContext.QuestionInformations.Include(x => x.QuestionCategory).FirstOrDefault(q => q.QuestionInformationID == id);

            if (questInfo == null)
            {
                throw new NotFoundException("Question", id);
            }

            QuestionDetailsBase existingQuestion = GetDerivedQuestionDetails(id, questInfo.QuestionDetailsType);

            if (existingQuestion == null)
            {
                throw new NotFoundException("Question", id);
            }

            if (_quizService.QuizGotSolveAttempts(questInfo.QuizID))
            {
                throw new EntityIsReferencedException("Question", questInfo.QuestionInformationID.ToString());
            }

            QuestionConversionHelper questionConversionHelper = new QuestionConversionHelper
            {
                Info = existingQuestion.QuestionInformation,
                Details = existingQuestion
            };

            if (updateQuestionDTO.QuestionCategoryID != null)
            {

                QuestionCategory category = _dbContext.QuestionCategories.FirstOrDefault(c => c.CategoryID == updateQuestionDTO.QuestionCategoryID);

                if (category != null)
                {
                    questionConversionHelper.Info.QuestionCategory = category;
                }
            }

            _mapper.Map(updateQuestionDTO, questionConversionHelper);

            _dbContext.SaveChanges();

            QuizQuestionDTO result = _mapper.Map<QuizQuestionDTO>(
                questionConversionHelper,
                opts => opts.Items["IncludeDetails"] = true
            );

            return result;
        }

        public QuizQuestionDTO CreateQuestion(CreateQuestionDTO questionDTO, int id)
        {
            QuestionCategory category = _dbContext.QuestionCategories.FirstOrDefault(c => c.CategoryID == questionDTO.QuestionCategoryID);

            if (category == null)
            {
                throw new NotFoundException("QuestionCategory", questionDTO.QuestionCategoryID.ToString());
            }

            Quiz quiz = _dbContext.Quizzes.Include(x => x.QuizSolutionAttempts).FirstOrDefault(q => q.QuizID == id);

            if (quiz == null)
            {
                throw new NotFoundException("Quiz", id.ToString());
            }

            if (quiz.QuizSolutionAttempts != null && quiz.QuizSolutionAttempts.Count() > 0)
            {
                throw new EntityIsReferencedException("The quiz already got solved by somebody, cant add now more quesitons");
            }

            QuestionConversionHelper questionConversionHelper = _mapper.Map<QuestionConversionHelper>(questionDTO);
            questionConversionHelper.Info.QuizID = id;
            questionConversionHelper.Info.Quiz = quiz;

            _dbContext.QuestionInformations.Add(questionConversionHelper.Info);


            int result = _dbContext.SaveChanges();

            if (result <= 0)
            {
                throw new DataNotSavedException("QuestionInfo cannot be saved");
            }

            result = SaveDerivedQuestionDetails(questionConversionHelper.Details, questionConversionHelper.Info.QuestionDetailsType);

            if (result <= 0)
            {
                _dbContext.QuestionInformations.Remove(questionConversionHelper.Info);
                _dbContext.SaveChanges();

                throw new DataNotSavedException("Question cannot be saved");
            }

            QuizQuestionDTO response = _mapper.Map<QuizQuestionDTO>(questionConversionHelper);

            return response;
        }

        private int SaveDerivedQuestionDetails(QuestionDetailsBase questionDetails, QuizQuestionType type)
        {

            if (type == QuizQuestionType.SingleChoice)
            {
                _dbContext.SingleChoiceQuestionDetails.Add((SingleChoiceQuestionDetails)questionDetails);

            }
            else if (type == QuizQuestionType.MultipleChoice)
            {
                _dbContext.MultipleChoiceQuestionDetails.Add((MultipleChoiceQuestionDetails)questionDetails);
            }
            else if (type == QuizQuestionType.TrueFalse)
            {
                _dbContext.TrueFalseQuestionDetails.Add((TrueFalseQuestionDetails)questionDetails);
            }
            else if (type == QuizQuestionType.FillIn)
            {
                _dbContext.FillInQuestionDetails.Add((FillInQuestionDetails)questionDetails);
            }

            int result = _dbContext.SaveChanges();

            return result;
        }

        private QuestionDetailsBase GetDerivedQuestionDetails(int id, QuizQuestionType type)
        {
            QuestionDetailsBase result = null;

            if (type == QuizQuestionType.SingleChoice)
            {
                result = _dbContext.SingleChoiceQuestionDetails.Include(x => x.QuestionInformation)
                                                               .Include(x => x.Answers)
                                                               .FirstOrDefault(d => d.QuestionInformationID == id);
            }
            else if (type == QuizQuestionType.MultipleChoice)
            {
                result = _dbContext.MultipleChoiceQuestionDetails.Include(x => x.QuestionInformation)
                                                                 .Include(x => x.Answers)
                                                                 .FirstOrDefault(d => d.QuestionInformationID == id);
            }
            else if (type == QuizQuestionType.TrueFalse)
            {
                result = _dbContext.TrueFalseQuestionDetails.Include(x => x.QuestionInformation)
                                                            .Include(x => x.CorrectAnswer)
                                                            .FirstOrDefault(d => d.QuestionInformationID == id);
            }
            else if (type == QuizQuestionType.FillIn)
            {
                result = _dbContext.FillInQuestionDetails.Include(x => x.QuestionInformation)
                                                         .Include(x => x.CorrectAnswer)
                                                         .FirstOrDefault(d => d.QuestionInformationID == id);
            }

            return result;
        }
    }
}