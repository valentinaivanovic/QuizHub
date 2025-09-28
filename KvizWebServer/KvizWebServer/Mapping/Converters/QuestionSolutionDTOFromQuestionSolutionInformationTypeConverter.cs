using AutoMapper;
using KvizWebServer.DTO.Quiz.Answer.Response;
using KvizWebServer.DTO.QuizSolutionAttempt.Response;
using KvizWebServer.Enums;
using KvizWebServer.Mapping.ConversionModels;
using KvizWebServer.Models.QuizSolution.SolutionDetails;
using KvizWebServer.Models.QuizSolution.UserAnswers;
using KvizWebServer.Models.Quizzes.Details;
using System.Collections.Generic;

namespace KvizWebServer.Mapping.Converters
{
    public class QuestionSolutionDTOFromQuestionSolutionInformationTypeConverter : ITypeConverter<QuestionSolutionDTOConversionHelper, QuestionSolutionDTO>
    {
        public QuestionSolutionDTO Convert(QuestionSolutionDTOConversionHelper source, QuestionSolutionDTO destination, ResolutionContext context)
        {
            QuestionSolutionDTO questionSolutionDTO = new QuestionSolutionDTO()
            {
                QuestionSolutionID = source.QuestionSolutionInformation.QuestionSolutionInformationID,
                QuestionType = source.QuestionSolutionInformation.QuestionInformation.QuestionDetailsType,
                CategoryName = source.QuestionSolutionInformation.QuestionInformation.QuestionCategory.Name,
                QuestionText = source.QuestionSolutionInformation.QuestionInformation.Text
            };

            if (questionSolutionDTO.QuestionType == QuizQuestionType.SingleChoice)
            {
                questionSolutionDTO.Answers = context.Mapper.Map<List<SimplifiedAnswerDTO>>((source.QuestionDetailsBase as SingleChoiceQuestionDetails).Answers);

                questionSolutionDTO.UserAnswers = new List<string>();

                if (source.QuestionSolutionDetailsBase != null)
                {
                    questionSolutionDTO.UserAnswers.Add((source.QuestionSolutionDetailsBase as SingleChoiceQuestionSolutionDetails).SingleChoiceQuestionUserAnswer.UserAnswerText);
                }
            }
            else if (questionSolutionDTO.QuestionType == QuizQuestionType.MultipleChoice)
            {
                questionSolutionDTO.Answers = context.Mapper.Map<List<SimplifiedAnswerDTO>>((source.QuestionDetailsBase as MultipleChoiceQuestionDetails).Answers);

                questionSolutionDTO.UserAnswers = new List<string>();

                if (source.QuestionSolutionDetailsBase != null)
                {
                    foreach (MultipleChoiceQuestionUserAnswer a in (source.QuestionSolutionDetailsBase as MultipleChoiceQuestionSolutionDetails).UserAnswers)
                    {
                        questionSolutionDTO.UserAnswers.Add(a.UserAnswerText);
                    }
                }
            }
            else if (questionSolutionDTO.QuestionType == QuizQuestionType.FillIn)
            {
                questionSolutionDTO.Answers = new List<SimplifiedAnswerDTO>()
                {
                    context.Mapper.Map<SimplifiedAnswerDTO>((source.QuestionDetailsBase as FillInQuestionDetails).CorrectAnswer)
                };

                questionSolutionDTO.UserAnswers = new List<string>();

                if (source.QuestionSolutionDetailsBase != null)
                {
                    questionSolutionDTO.UserAnswers.Add((source.QuestionSolutionDetailsBase as FillInQuestionSolutionDetails).FillInQuestionUserAnswer.UserAnswerText);
                }
                ;
            }
            else if (questionSolutionDTO.QuestionType == QuizQuestionType.TrueFalse)
            {
                questionSolutionDTO.Answers = new List<SimplifiedAnswerDTO>()
                {
                    context.Mapper.Map<SimplifiedAnswerDTO>((source.QuestionDetailsBase as TrueFalseQuestionDetails).CorrectAnswer)
                };

                questionSolutionDTO.UserAnswers = new List<string>();

                if (source.QuestionSolutionDetailsBase != null)
                {
                    questionSolutionDTO.UserAnswers.Add((source.QuestionSolutionDetailsBase as TrueFalseQuestionSolutionDetails).TrueFalseQuestionUserAnswer.UserAnswerText);
                }
                ;
            }

            return questionSolutionDTO;
        }
    }
}