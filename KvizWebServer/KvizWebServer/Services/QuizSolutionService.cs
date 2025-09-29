using AutoMapper;
using KvizWebServer.DTO.QuizSolutionAttempt.Request;
using KvizWebServer.DTO.QuizSolutionAttempt.Response;
using KvizWebServer.Enums;
using KvizWebServer.Exceptions;
using KvizWebServer.Infrastructure;
using KvizWebServer.Interfaces;
using KvizWebServer.Mapping.ConversionModels;
using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.QuizSolution;
using KvizWebServer.Models.QuizSolution.SolutionDetails;
using KvizWebServer.Models.Quizzes;
using KvizWebServer.Models.User;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KvizWebServer.Services
{
    public class QuizSolutionService : IQuizSolutionService
    {
        private readonly IMapper _mapper;
        private readonly QuizHubDbContext _dbContext;

        public QuizSolutionService(IMapper mapper, QuizHubDbContext dbContext)
        {
            _mapper = mapper;
            _dbContext = dbContext;
        }

        public QuizSolutionAttemptResultDTO SolveQuiz(string Username, int QuizID, SolveQuizDTO solveQuizDTO)
        {
            Quiz quiz = _dbContext.Quizzes.Include(q => q.QuestionInformations)
                                          .FirstOrDefault(q => q.QuizID == QuizID);

            if (quiz == null)
            {
                throw new NotFoundException("Quiz", QuizID);
            }
            else if (quiz.Available == false)
            {
                throw new NotAvailableException("Quiz", QuizID.ToString());
            }

            User user = _dbContext.Users.FirstOrDefault(u => u.Username == Username);

            if (quiz == null)
            {
                throw new NotFoundException("User", Username);
            }

            List<QuestionDetailsBase> questionDetailsBases = GetQuestionDetailsForQuiz(quiz.QuestionInformations);

            QuizSolutionConvertionHelper quizSolutionConvertionHelper = new QuizSolutionConvertionHelper()
            {
                QuestionDetails = questionDetailsBases,
                User = user,
                Quiz = quiz,
                QuizSolutionAttempt = null,
                QuestionsSolutionDetailsBases = null
            };

            _mapper.Map(solveQuizDTO, quizSolutionConvertionHelper);

            _dbContext.QuizSolutionAttempts.Add(quizSolutionConvertionHelper.QuizSolutionAttempt);

            int result = _dbContext.SaveChanges();

            if (result < 0)
            {
                throw new DataNotSavedException("The solve attempt cannot be saved");
            }

            result = SaveDerivedQuestionSolutionDetails(quizSolutionConvertionHelper.QuestionsSolutionDetailsBases);

            if (result < 0)
            {
                _dbContext.QuizSolutionAttempts.Remove(quizSolutionConvertionHelper.QuizSolutionAttempt);

                throw new DataNotSavedException("The solve attempt cannot be saved");
            }

            QuizSolutionAttemptResultDTO response = new QuizSolutionAttemptResultDTO()
            {
                QuizSolutionAttemptID = quizSolutionConvertionHelper.QuizSolutionAttempt.QuizSolutionAttemptID,
                QuizSolutionAttempt = _mapper.Map<QuizSolutionAttemptDTO>(quizSolutionConvertionHelper.QuizSolutionAttempt),
                Information = _mapper.Map<QuizSolutionAttemptInfoDTO>(quizSolutionConvertionHelper.QuizSolutionAttempt)
            };

            return response;
        }

        public QuestionSolutionDTO GetQuestionSolution(int QuestionSolutionID)
        {
            QuestionSolutionInformation questionSolutionInformation = _dbContext.QuestionSolutions.Include(x => x.QuestionInformation)
                                                                                                      .ThenInclude(x => x.QuestionCategory)
                                                                                                  .Include(x => x.QuizSolutionAttemptInformation)
                                                                                                      .ThenInclude(x => x.Quiz)
                                                                                                  .FirstOrDefault(x => x.QuestionSolutionInformationID == QuestionSolutionID);
            if (questionSolutionInformation == null)
            {
                throw new NotFoundException("QuestionSolution Information", QuestionSolutionID.ToString());
            }

            QuestionDetailsBase questionDetailsBase = GetQuestionDetailForQuiz(questionSolutionInformation);

            if (questionDetailsBase == null)
            {
                throw new NotFoundException("QuestionSolution", QuestionSolutionID.ToString());
            }

            QuestionSolutionDetailsBase questionSolutionDetails = GetQuestionSolutionDetails(questionSolutionInformation);

            QuestionSolutionDTOConversionHelper questionSolutionDTOConversionHelper = new QuestionSolutionDTOConversionHelper()
            {
                QuestionSolutionInformation = questionSolutionInformation,
                QuestionDetailsBase = questionDetailsBase,
                QuestionSolutionDetailsBase = questionSolutionDetails
            };

            QuestionSolutionDTO response = _mapper.Map<QuestionSolutionDTO>(questionSolutionDTOConversionHelper);

            response.QuestionID = questionSolutionInformation.QuestionInformationID;

            return response;
        }

        public List<QuizSolutionAttemptsDTO> GetSolveAttemptsForUser(string Username)
        {
            User user = _dbContext.Users.Include(x => x.QuizSolutionAttempts)
                                            .ThenInclude(x => x.Quiz)
                                        .Include(x => x.QuizSolutionAttempts)
                                            .ThenInclude(x => x.QuestionSolutionInformations)
                                                .ThenInclude(x => x.QuestionInformation)
                                                    .ThenInclude(x => x.QuestionCategory)
                                        .FirstOrDefault(x => x.Username == Username);

            if (user == null)
            {
                throw new NotFoundException("User", Username);
            }

            if (user.QuizSolutionAttempts.Count() == 0)
            {
                return new List<QuizSolutionAttemptsDTO>();
            }

            List<QuizSolutionAttemptsDTO> response = user.QuizSolutionAttempts.GroupBy(a => a.Quiz.QuizID)
                                                                             .Select(g => new QuizSolutionAttemptsDTO
                                                                             {
                                                                                 Information = _mapper.Map<QuizSolutionAttemptInfoDTO>(g.OrderByDescending(a => a.AttemptDate).First()),
                                                                                 SolutionAttempts = _mapper.Map<List<QuizSolutionAttemptDTO>>(g.OrderByDescending(a => a.AttemptDate).ToList()),
                                                                                 LastPercentages = g.OrderByDescending(a => a.AttemptDate)
                                                                                                    .Take(5)
                                                                                                    .Select(a => a.ScorePercentage)
                                                                                                    .ToList()
                                                                             }).ToList();

            return response;
        }

        public QuizSolutionTopListDTO GetTopListForQuiz(string Username, int QuizID, DateTime StartTime)
        {
            Quiz quiz = _dbContext.Quizzes.Include(x => x.QuizSolutionAttempts)
                                             .ThenInclude(x => x.User)
                                          .FirstOrDefault(x => x.QuizID == QuizID);

            if (quiz == null)
            {
                throw new NotFoundException("Quiz", QuizID.ToString());
            }

            List<QuizSolutionAttempt> bestAttempts = quiz.QuizSolutionAttempts
                                                        .Where(a => a.AttemptDate >= StartTime)
                                                        .GroupBy(a => a.User.Username)
                                                        .Select(g => g
                                                            .OrderByDescending(a => a.ScorePoints)
                                                            .ThenBy(a => a.AttemptDate)
                                                            .First())
                                                        .OrderByDescending(a => a.ScorePoints)
                                                        .ThenBy(a => a.AttemptDate)
                                                        .ToList();

            int userPostion = bestAttempts.FindIndex(a => a.User.Username == Username) + 1;


            QuizSolutionTopListDTO response = new QuizSolutionTopListDTO()
            {
                CurrentPosition = userPostion,
                TopList = _mapper.Map<List<QuizSolutionTopListElement>>(bestAttempts)
            };

            return response;
        }

        public bool QuestionSolutionIsByUsername(string Username, int questionSolutionID)
        {
            QuestionSolutionInformation questionSolutionInformation = _dbContext.QuestionSolutions
                                                                                .Include(x => x.QuizSolutionAttemptInformation)
                                                                                .FirstOrDefault(x => x.QuestionSolutionInformationID == questionSolutionID);

            if (questionSolutionInformation == null)
            {
                throw new NotFoundException("Question solution with id: " + questionSolutionID + " doesnt exists");
            }

            if (questionSolutionInformation.QuizSolutionAttemptInformation.Username != Username)
            {
                throw new UnauthorizedException("Not authorized for accessing the question solution with id: " + questionSolutionID);
            }

            return true;
        }

        public bool QuizSolutionIsByUsername(string Username, int quizSolutionID)
        {
            QuizSolutionAttempt quizSolution = _dbContext.QuizSolutionAttempts.Include(q => q.Quiz)
                                                                              .FirstOrDefault(q => q.QuizSolutionAttemptID == quizSolutionID);

            if (quizSolution == null)
            {
                throw new NotFoundException("Quiz Solution with id: " + quizSolutionID + " doesnt exists");
            }

            if (quizSolution.Username != Username)
            {
                throw new UnauthorizedException("Not authorized for accessing the quiz solution with id: " + quizSolutionID);
            }

            return true;
        }

        private List<QuestionDetailsBase> GetQuestionDetailsForQuiz(List<QuestionInformation> questionInfos)
        {
            List<QuestionDetailsBase> result = new List<QuestionDetailsBase>();
            QuestionDetailsBase q = null;

            foreach (QuestionInformation questInfo in questionInfos)
            {
                if (questInfo.QuestionDetailsType == QuizQuestionType.SingleChoice)
                {
                    q = _dbContext.SingleChoiceQuestionDetails.Include(x => x.QuestionInformation)
                                                              .Include(x => x.Answers)
                                                              .FirstOrDefault(d => d.QuestionInformationID == questInfo.QuestionInformationID);

                    if (q != null)
                    {
                        result.Add(q);
                    }
                }
                else if (questInfo.QuestionDetailsType == QuizQuestionType.MultipleChoice)
                {
                    q = _dbContext.MultipleChoiceQuestionDetails.Include(x => x.QuestionInformation)
                                                                .Include(x => x.Answers)
                                                                .FirstOrDefault(d => d.QuestionInformationID == questInfo.QuestionInformationID);
                    if (q != null)
                    {
                        result.Add(q);
                    }
                }
                else if (questInfo.QuestionDetailsType == QuizQuestionType.TrueFalse)
                {
                    q = _dbContext.TrueFalseQuestionDetails.Include(x => x.QuestionInformation)
                                                           .Include(x => x.CorrectAnswer)
                                                           .FirstOrDefault(d => d.QuestionInformationID == questInfo.QuestionInformationID);
                    if (q != null)
                    {
                        result.Add(q);
                    }
                }
                else if (questInfo.QuestionDetailsType == QuizQuestionType.FillIn)
                {
                    q = _dbContext.FillInQuestionDetails.Include(x => x.QuestionInformation)
                                                        .Include(x => x.CorrectAnswer)
                                                        .FirstOrDefault(d => d.QuestionInformationID == questInfo.QuestionInformationID);
                    if (q != null)
                    {
                        result.Add(q);
                    }
                }
            }

            return result;
        }

        private QuestionSolutionDetailsBase GetQuestionSolutionDetails(QuestionSolutionInformation questInfo)
        {
            QuestionSolutionDetailsBase q = null;

            if (questInfo.QuestionSolutionType == QuizQuestionType.SingleChoice)
            {
                q = _dbContext.SingleChoiceQuestionSolutionDetails.Include(x => x.SingleChoiceQuestionUserAnswer)
                                                                  .FirstOrDefault(d => d.QuestionSolutionInformationID == questInfo.QuestionSolutionInformationID);
            }
            else if (questInfo.QuestionSolutionType == QuizQuestionType.MultipleChoice)
            {
                q = _dbContext.MultipleChoiceQuestionSolutionDetails.Include(x => x.UserAnswers)
                                                                    .FirstOrDefault(d => d.QuestionSolutionInformationID == questInfo.QuestionSolutionInformationID);
            }
            else if (questInfo.QuestionSolutionType == QuizQuestionType.TrueFalse)
            {
                q = _dbContext.TrueFalseQuestionSolutionDetails.Include(x => x.TrueFalseQuestionUserAnswer)
                                                               .FirstOrDefault(d => d.QuestionSolutionInformationID == questInfo.QuestionSolutionInformationID);
            }
            else if (questInfo.QuestionSolutionType == QuizQuestionType.FillIn)
            {
                q = _dbContext.FillInQuestionSolutionDetails.Include(x => x.FillInQuestionUserAnswer)
                                                            .FirstOrDefault(d => d.QuestionSolutionInformationID == questInfo.QuestionSolutionInformationID);
            }

            return q;
        }

        private QuestionDetailsBase GetQuestionDetailForQuiz(QuestionSolutionInformation questInfo)
        {
            QuestionDetailsBase q = null;

            if (questInfo.QuestionSolutionType == QuizQuestionType.SingleChoice)
            {
                q = _dbContext.SingleChoiceQuestionDetails.Include(x => x.QuestionInformation)
                                                          .Include(x => x.Answers)
                                                          .FirstOrDefault(d => d.QuestionInformationID == questInfo.QuestionInformationID);
            }
            else if (questInfo.QuestionSolutionType == QuizQuestionType.MultipleChoice)
            {
                q = _dbContext.MultipleChoiceQuestionDetails.Include(x => x.QuestionInformation)
                                                            .Include(x => x.Answers)
                                                            .FirstOrDefault(d => d.QuestionInformationID == questInfo.QuestionInformationID);
            }
            else if (questInfo.QuestionSolutionType == QuizQuestionType.TrueFalse)
            {
                q = _dbContext.TrueFalseQuestionDetails.Include(x => x.QuestionInformation)
                                                       .Include(x => x.CorrectAnswer)
                                                       .FirstOrDefault(d => d.QuestionInformationID == questInfo.QuestionInformationID);
            }
            else if (questInfo.QuestionSolutionType == QuizQuestionType.FillIn)
            {
                q = _dbContext.FillInQuestionDetails.Include(x => x.QuestionInformation)
                                                    .Include(x => x.CorrectAnswer)
                                                    .FirstOrDefault(d => d.QuestionInformationID == questInfo.QuestionInformationID);
            }

            return q;
        }

        private int SaveDerivedQuestionSolutionDetails(List<QuestionSolutionDetailsBase> questionSolutionDetails)
        {

            foreach (QuestionSolutionDetailsBase qsd in questionSolutionDetails)
            {
                if (qsd.QuestionSolutionInformation.QuestionSolutionType == QuizQuestionType.SingleChoice)
                {
                    _dbContext.SingleChoiceQuestionSolutionDetails.Add((SingleChoiceQuestionSolutionDetails)qsd);
                }
                else if (qsd.QuestionSolutionInformation.QuestionSolutionType == QuizQuestionType.MultipleChoice)
                {
                    _dbContext.MultipleChoiceQuestionSolutionDetails.Add((MultipleChoiceQuestionSolutionDetails)qsd);
                }
                else if (qsd.QuestionSolutionInformation.QuestionSolutionType == QuizQuestionType.TrueFalse)
                {
                    _dbContext.TrueFalseQuestionSolutionDetails.Add((TrueFalseQuestionSolutionDetails)qsd);
                }
                else if (qsd.QuestionSolutionInformation.QuestionSolutionType == QuizQuestionType.FillIn)
                {
                    _dbContext.FillInQuestionSolutionDetails.Add((FillInQuestionSolutionDetails)qsd);
                }

            }

            int result = _dbContext.SaveChanges();

            return result;
        }

        public QuizSolutionAttemptResultDTO GetQuizSolutionAttempt(int quizSolutionAttempt)
        {
            QuizSolutionAttempt quizSolution = _dbContext.QuizSolutionAttempts.Include(q => q.Quiz)
                                                                              .Include(q => q.QuestionSolutionInformations)
                                                                              .FirstOrDefault(q => q.QuizSolutionAttemptID == quizSolutionAttempt);

            if (quizSolution == null)
            {
                throw new NotFoundException("QuizSolutionAttempt", quizSolutionAttempt);
            }

            List<QuestionSolutionDetailsBase> detailsBases = new List<QuestionSolutionDetailsBase>();

            foreach (QuestionSolutionInformation q in quizSolution.QuestionSolutionInformations)
            {
                QuestionSolutionDetailsBase res = GetQuestionSolutionDetails(q);

                if (res != null)
                {
                    detailsBases.Add(res);
                }

            }

            QuizSolutionAttemptResultDTO response = new QuizSolutionAttemptResultDTO()
            {
                QuizSolutionAttempt = _mapper.Map<QuizSolutionAttemptDTO>(quizSolution),
                Information = _mapper.Map<QuizSolutionAttemptInfoDTO>(quizSolution)
            };

            return response;
        }

        public QuizSolutionTopListDTO GetGlobalTopList(string Username)
        {
            List<QuizSolutionTopListElement> rankings = _dbContext.Users
                                                            .Include(u => u.QuizSolutionAttempts)
                                                            .Select(u => new QuizSolutionTopListElement
                                                            {
                                                                UserName = u.Username,
                                                                Points = u.QuizSolutionAttempts.Sum(a => (double?)a.ScorePoints) ?? 0
                                                            })
                                                            .OrderByDescending(r => r.Points)
                                                            .ToList();

            int position = rankings.FindIndex(r => r.UserName == Username);

            QuizSolutionTopListDTO response = new QuizSolutionTopListDTO
            {
                CurrentPosition = position + 1,
                TopList = rankings
            };

            return response;
        }
    }
}
