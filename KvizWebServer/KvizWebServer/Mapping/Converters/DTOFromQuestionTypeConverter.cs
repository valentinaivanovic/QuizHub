using AutoMapper;
using KvizWebServer.DTO.Answer.Response;
using KvizWebServer.DTO.QuizQuestion.Response;
using KvizWebServer.Enums;
using KvizWebServer.Mapping.ConversionModels;
using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.Quizzes;
using KvizWebServer.Models.Quizzes.Details;
using System.Collections.Generic;
using System.Linq;

namespace KvizWebServer.Mapping.Converters
{
    public class DTOFromQuestionTypeConverter : ITypeConverter<QuestionConversionHelper, QuizQuestionDTO>
    {
        public QuizQuestionDTO Convert(QuestionConversionHelper source, QuizQuestionDTO destination, ResolutionContext context)
        {
            bool includeDetails = context.Options.Items.ContainsKey("IncludeDetails") && (bool)context.Options.Items["IncludeDetails"];

            if (source.Details == null || source.Info == null)
            {
                return null;
            }

            QuestionInformation questInfo = source.Info;
            QuestionDetailsBase question = source.Details;
            QuizQuestionDTO quizQuestionDTO = null;

            if (questInfo.QuestionDetailsType == QuizQuestionType.SingleChoice)
            {
                SingleChoiceQuestionDetails singleChoiceQuestionDetails = (SingleChoiceQuestionDetails)question;

                List<AnswerDTO> answer = singleChoiceQuestionDetails.Answers.Select(a => new AnswerDTO
                {
                    AnswerID = a.AnswerID,
                    AnswerText = a.AnswerText,
                    IsCorrect = includeDetails ? a.IsCorrect : (bool?)null
                })
                .ToList();

                quizQuestionDTO = new QuizQuestionDTO
                {
                    QuestionID = questInfo.QuestionInformationID,
                    Text = questInfo.Text,
                    Type = QuizQuestionType.SingleChoice,
                    QuestionCategory = questInfo.QuestionCategory.Name,
                    Answers = answer
                };

            }
            else if (questInfo.QuestionDetailsType == QuizQuestionType.MultipleChoice)
            {
                MultipleChoiceQuestionDetails multipleChoiceQuestion = (MultipleChoiceQuestionDetails)question;

                List<AnswerDTO> answer = multipleChoiceQuestion.Answers.Select(a => new AnswerDTO
                {
                    AnswerID = a.AnswerID,
                    AnswerText = a.AnswerText,
                    IsCorrect = includeDetails ? a.IsCorrect : (bool?)null
                })
                .ToList();

                quizQuestionDTO = new QuizQuestionDTO
                {
                    QuestionID = questInfo.QuestionInformationID,
                    Text = questInfo.Text,
                    Type = QuizQuestionType.MultipleChoice,
                    QuestionCategory = questInfo.QuestionCategory.Name,
                    Answers = answer
                };

            }
            else if (questInfo.QuestionDetailsType == QuizQuestionType.TrueFalse)
            {
                TrueFalseQuestionDetails trueFalseQuestion = (TrueFalseQuestionDetails)question;

                quizQuestionDTO = new QuizQuestionDTO
                {
                    QuestionID = questInfo.QuestionInformationID,
                    Text = questInfo.Text,
                    Type = QuizQuestionType.TrueFalse,
                    QuestionCategory = questInfo.QuestionCategory.Name,
                    Answer = new AnswerDTO
                    {
                        AnswerID = trueFalseQuestion.CorrectAnswer.AnswerID,
                        AnswerText = includeDetails ? trueFalseQuestion.CorrectAnswer.AnswerText : null,
                        IsCorrect = includeDetails ? trueFalseQuestion.CorrectAnswer.IsCorrect : (bool?)null
                    }
                };
            }
            else if (questInfo.QuestionDetailsType == QuizQuestionType.FillIn)
            {
                FillInQuestionDetails fillInQuestion = (FillInQuestionDetails)question;

                quizQuestionDTO = new QuizQuestionDTO
                {
                    QuestionID = questInfo.QuestionInformationID,
                    Text = questInfo.Text,
                    Type = QuizQuestionType.FillIn,
                    QuestionCategory = questInfo.QuestionCategory.Name,
                    Answer = new AnswerDTO
                    {
                        AnswerID = fillInQuestion.CorrectAnswer.AnswerID,
                        AnswerText = includeDetails ? fillInQuestion.CorrectAnswer.AnswerText : null,
                        IsCorrect = includeDetails ? fillInQuestion.CorrectAnswer.IsCorrect : (bool?)null
                    }
                };
            }

            return quizQuestionDTO;
        }
    }
}