using AutoMapper;
using KvizWebServer.DTO.QuizSolutionAttempt.Request;
using KvizWebServer.Enums;
using KvizWebServer.Exceptions;
using KvizWebServer.Mapping.ConversionModels;
using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.QuizSolution;
using KvizWebServer.Models.QuizSolution.SolutionDetails;
using KvizWebServer.Models.QuizSolution.UserAnswers;
using KvizWebServer.Models.Quizzes;
using KvizWebServer.Models.Quizzes.Answer;
using KvizWebServer.Models.Quizzes.Details;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace KvizWebServer.Mapping.Converters
{
    public class QuizSolutionFromDTOTypeConverter : ITypeConverter<SolveQuizDTO, QuizSolutionConvertionHelper>
    {
        public QuizSolutionConvertionHelper Convert(SolveQuizDTO source, QuizSolutionConvertionHelper destination, ResolutionContext context)
        {
            if (destination.Quiz == null || destination.Quiz.QuestionInformations == null || destination.User == null || destination.QuestionDetails == null
              || destination.QuestionDetails.Count != destination.Quiz.QuestionInformations.Count)
            {
                throw new InternalException("Internal Exception");
            }
            else
            {
                bool allMatch = destination.QuestionDetails.All(d => destination.Quiz.QuestionInformations.Any(qi => qi.QuestionInformationID == d.QuestionInformationID));

                if (!allMatch)
                {
                    throw new InternalException("Internal Exception");
                }
            }

            bool allValid = source.SolvesQuestions.All(sq => destination.Quiz.QuestionInformations.Any(qi => qi.QuestionInformationID == sq.QuestionID));

            if (!allValid)
            {
                throw new BadRequestException("The request contains answer for questions, which isn't part of the current quiz");
            }

            if (destination.Quiz.TimeLimit < source.Duration)
            {
                throw new BadRequestException("The quiz duration cannot larger then the max solve time for the quiz");
            }

            int NumberOfCorrectAnswer = 0;
            int NumberOfBadAnswers = 0;
            int NumberOfAllAnswers = 0;

            QuizSolutionAttempt attempt = new QuizSolutionAttempt
            {
                Quiz = destination.Quiz,
                QuizId = destination.Quiz.QuizID,
                User = destination.User,
                Username = destination.User.Username,
                Duration = source.Duration,
                AttemptDate = DateTime.Now
            };

            destination.QuestionsSolutionDetailsBases = new List<QuestionSolutionDetailsBase>();
            attempt.QuestionSolutionInformations = new List<QuestionSolutionInformation>();

            foreach (QuestionInformation questInfo in destination.Quiz.QuestionInformations)
            {
                //paired the QuestInfo<--->QuestDetails and paired also with SolveQuestionDTO

                QuestionDetailsBase questionDetails = destination.QuestionDetails.FirstOrDefault(x => x.QuestionInformationID == questInfo.QuestionInformationID);
                SolveQuestionDTO currentQuestSolution = source.SolvesQuestions.FirstOrDefault(x => x.QuestionID == questInfo.QuestionInformationID);

                QuestionSolutionInformation questionSolutionInformation = new QuestionSolutionInformation()
                {
                    QuestionSolutionType = questInfo.QuestionDetailsType,
                    QuizSolutionAttemptInformation = attempt,
                    QuestionInformation = questInfo,
                    QuestionInformationID = questInfo.QuestionInformationID
                };

                if (questInfo.QuestionDetailsType == QuizQuestionType.SingleChoice)
                {

                    NumberOfAllAnswers++;

                    if (currentQuestSolution == null || currentQuestSolution.SingleUserAnswer == null)
                    {
                        attempt.QuestionSolutionInformations.Add(questionSolutionInformation);
                        continue;
                    }

                    SingleChoiceQuestionDetails specifiedQuestDetails = (SingleChoiceQuestionDetails)questionDetails;

                    SingleChoiceQuestionSolutionDetails questionSolutionDetailsBase = new SingleChoiceQuestionSolutionDetails()
                    {
                        QuestionSolutionInformation = questionSolutionInformation,
                        SingleChoiceQuestionUserAnswer = new SingleChoiceQuestionUserAnswer()
                    };

                    questionSolutionDetailsBase.SingleChoiceQuestionUserAnswer.SingleChoiceQuestionSolutionDetails = questionSolutionDetailsBase;

                    SingleChoiceQuestionAnswer singleChoiceQuestionAnswer = specifiedQuestDetails.Answers.Find(x => x.AnswerText == currentQuestSolution.SingleUserAnswer);

                    if (singleChoiceQuestionAnswer == null)
                    {
                        throw new BadRequestException("The Answer must be selected from the available answers");
                    }

                    if (singleChoiceQuestionAnswer.IsCorrect)
                    {
                        NumberOfCorrectAnswer++;
                    }
                    else
                    {
                        NumberOfBadAnswers++;
                    }

                    questionSolutionDetailsBase.SingleChoiceQuestionUserAnswer.UserAnswerText = currentQuestSolution.SingleUserAnswer;

                    attempt.QuestionSolutionInformations.Add(questionSolutionInformation);
                    destination.QuestionsSolutionDetailsBases.Add(questionSolutionDetailsBase);
                }
                else if ((questInfo.QuestionDetailsType == QuizQuestionType.MultipleChoice))
                {
                    MultipleChoiceQuestionDetails specifiedQuestDetails = (MultipleChoiceQuestionDetails)questionDetails;

                    NumberOfAllAnswers += specifiedQuestDetails.Answers.Count(x => x.IsCorrect == true);

                    if (currentQuestSolution == null || currentQuestSolution.MultipleUserAnswers == null)
                    {
                        attempt.QuestionSolutionInformations.Add(questionSolutionInformation);
                        continue;
                    }

                    MultipleChoiceQuestionSolutionDetails questionSolutionDetailsBase = new MultipleChoiceQuestionSolutionDetails()
                    {
                        QuestionSolutionInformation = questionSolutionInformation,
                        UserAnswers = new List<MultipleChoiceQuestionUserAnswer>()
                    };

                    foreach (string ans in currentQuestSolution.MultipleUserAnswers)
                    {
                        MultipleChoiceQuestionAnswer multipleChoiceQuestionAnswer = specifiedQuestDetails.Answers.Find(x => x.AnswerText == ans);

                        if (multipleChoiceQuestionAnswer == null)
                        {
                            throw new BadRequestException("The Answer must be selected from the available answers");
                        }

                        if (multipleChoiceQuestionAnswer.IsCorrect)
                        {
                            NumberOfCorrectAnswer++;
                        }
                        else
                        {
                            NumberOfBadAnswers++;
                        }

                        MultipleChoiceQuestionUserAnswer multipleChoiceQuestionUserAnswer = new MultipleChoiceQuestionUserAnswer()
                        {
                            UserAnswerText = ans,
                            MultipleChoiceQuestionSolutionDetails = questionSolutionDetailsBase
                        };

                        (questionSolutionDetailsBase as MultipleChoiceQuestionSolutionDetails).UserAnswers.Add(multipleChoiceQuestionUserAnswer);
                    }

                    attempt.QuestionSolutionInformations.Add(questionSolutionInformation);
                    destination.QuestionsSolutionDetailsBases.Add(questionSolutionDetailsBase);
                }
                else if (questInfo.QuestionDetailsType == QuizQuestionType.TrueFalse)
                {
                    NumberOfAllAnswers++;

                    if (currentQuestSolution == null || currentQuestSolution.TrueFalseUserAnswer == null)
                    {
                        attempt.QuestionSolutionInformations.Add(questionSolutionInformation);
                        continue;
                    }

                    TrueFalseQuestionDetails specifiedQuestDetails = (TrueFalseQuestionDetails)questionDetails;

                    TrueFalseQuestionSolutionDetails questionSolutionDetailsBase = new TrueFalseQuestionSolutionDetails()
                    {
                        QuestionSolutionInformation = questionSolutionInformation,
                        TrueFalseQuestionUserAnswer = new TrueFalseQuestionUserAnswer()
                    };

                    questionSolutionDetailsBase.TrueFalseQuestionUserAnswer.TrueFalseQuestionSolutionDetails = questionSolutionDetailsBase;

                    if (specifiedQuestDetails.CorrectAnswer.IsCorrect == currentQuestSolution.TrueFalseUserAnswer)
                    {
                        NumberOfCorrectAnswer++;
                    }
                    else
                    {
                        NumberOfBadAnswers++;
                    }

                    questionSolutionDetailsBase.TrueFalseQuestionUserAnswer.UserAnswerText = (bool)currentQuestSolution.TrueFalseUserAnswer ? "True" : "False";

                    attempt.QuestionSolutionInformations.Add(questionSolutionInformation);
                    destination.QuestionsSolutionDetailsBases.Add(questionSolutionDetailsBase);
                }
                else if (questInfo.QuestionDetailsType == QuizQuestionType.FillIn)
                {
                    NumberOfAllAnswers++;

                    if (currentQuestSolution == null || currentQuestSolution.SingleUserAnswer == null)
                    {
                        attempt.QuestionSolutionInformations.Add(questionSolutionInformation);
                        continue;
                    }

                    FillInQuestionDetails specifiedQuestDetails = (FillInQuestionDetails)questionDetails;

                    FillInQuestionSolutionDetails questionSolutionDetailsBase = new FillInQuestionSolutionDetails()
                    {
                        QuestionSolutionInformation = questionSolutionInformation,
                        FillInQuestionUserAnswer = new FillInQuestionUserAnswer()
                    };

                    questionSolutionDetailsBase.FillInQuestionUserAnswer.FillInQuestionSolutionDetails = questionSolutionDetailsBase;

                    if (specifiedQuestDetails.CorrectAnswer.AnswerText.Trim().ToLower() == currentQuestSolution.SingleUserAnswer.Trim().ToLower())
                    {
                        NumberOfCorrectAnswer++;
                    }
                    else
                    {
                        NumberOfBadAnswers++;
                    }

                    questionSolutionDetailsBase.FillInQuestionUserAnswer.UserAnswerText = currentQuestSolution.SingleUserAnswer;

                    attempt.QuestionSolutionInformations.Add(questionSolutionInformation);
                    destination.QuestionsSolutionDetailsBases.Add(questionSolutionDetailsBase);
                }
                else
                {
                    throw new BadRequestException("The provided QuestionType doesnt extists");
                }
            }

            destination.QuizSolutionAttempt = attempt;

            double scorePoint = Math.Max(0, (NumberOfCorrectAnswer * 10 - NumberOfBadAnswers * 5));

            scorePoint = Math.Round(scorePoint);

            double maxPoint = NumberOfAllAnswers * 10;

            double percentage = maxPoint > 0 ? (scorePoint / maxPoint) * 100 : 0;

            destination.QuizSolutionAttempt.NumberOfAllAnswers = NumberOfAllAnswers;
            destination.QuizSolutionAttempt.NumberOfBadAnswers = NumberOfBadAnswers;
            destination.QuizSolutionAttempt.NumberOfCorrectAnswers = NumberOfCorrectAnswer;
            destination.QuizSolutionAttempt.ScorePercentage = percentage;
            destination.QuizSolutionAttempt.ScorePoints = scorePoint;

            return destination;
        }
    }
}