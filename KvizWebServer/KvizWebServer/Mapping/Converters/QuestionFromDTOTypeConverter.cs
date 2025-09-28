using AutoMapper;
using KvizWebServer.DTO.QuizQuestion.Request;
using KvizWebServer.Enums;
using KvizWebServer.Exceptions;
using KvizWebServer.Mapping.ConversionModels;
using KvizWebServer.Models.Quizzes;
using KvizWebServer.Models.Quizzes.Answer;
using KvizWebServer.Models.Quizzes.Details;
using System.Collections.Generic;
using System.Linq;

namespace KvizWebServer.Mapping.Converters
{
    public class QuestionFromDTOTypeConverter : ITypeConverter<CreateQuestionDTO, QuestionConversionHelper>
    {
        public QuestionConversionHelper Convert(CreateQuestionDTO source, QuestionConversionHelper destination, ResolutionContext context)
        {
            QuestionConversionHelper result = new QuestionConversionHelper();

            result.Info = new QuestionInformation
            {
                Text = source.Text,
                QuestionCategoryID = source.QuestionCategoryID,
                QuestionDetailsType = source.Type,
            };

            if (source.Type == QuizQuestionType.SingleChoice)
            {
                List<SingleChoiceQuestionAnswer> answers = context.Mapper.Map<List<SingleChoiceQuestionAnswer>>(source.Answers);

                bool hasDuplicates = answers.GroupBy(a => a.AnswerText.Trim().ToLower()).Any(g => g.Count() > 1);

                if (hasDuplicates)
                {
                    throw new BadRequestException("Each asnwer must be unique");
                }

                answers.ForEach(x => x.AnswerID = 0);

                result.Details = new SingleChoiceQuestionDetails
                {
                    QuestionInformation = result.Info,
                    QuestionDetailsID = 0,
                    Answers = answers
                };

                (result.Details as SingleChoiceQuestionDetails).Answers.ForEach(x => x.SingleChoiceQuestionDetails = (SingleChoiceQuestionDetails)result.Details);

            }
            else if (source.Type == QuizQuestionType.MultipleChoice)
            {
                List<MultipleChoiceQuestionAnswer> answers = context.Mapper.Map<List<MultipleChoiceQuestionAnswer>>(source.Answers);

                bool hasDuplicates = answers.GroupBy(a => a.AnswerText.Trim().ToLower()).Any(g => g.Count() > 1);

                if (hasDuplicates)
                {
                    throw new BadRequestException("Each asnwer must be unique");
                }

                answers.ForEach(x => x.AnswerID = 0);

                result.Details = new MultipleChoiceQuestionDetails
                {
                    QuestionInformation = result.Info,
                    QuestionDetailsID = 0,
                    Answers = answers
                };

                (result.Details as MultipleChoiceQuestionDetails).Answers.ForEach(x => x.MultipleChoiceQuestionDetails = (MultipleChoiceQuestionDetails)result.Details);
            }
            else if (source.Type == QuizQuestionType.TrueFalse)
            {
                result.Details = new TrueFalseQuestionDetails
                {
                    QuestionInformation = result.Info,
                    QuestionDetailsID = 0,
                    CorrectAnswer = new TrueFalseQuestionAnswer
                    {
                        AnswerID = 0,
                        AnswerText = (bool)source.TrueFalseAnswer ? "True" : "False",
                        IsCorrect = (bool)source.TrueFalseAnswer
                    }
                };

                (result.Details as TrueFalseQuestionDetails).CorrectAnswer.TrueFalseQuestionDetails = (TrueFalseQuestionDetails)result.Details;
            }
            else if (source.Type == QuizQuestionType.FillIn)
            {
                result.Details = new FillInQuestionDetails
                {
                    QuestionInformation = result.Info,
                    QuestionDetailsID = 0,
                    CorrectAnswer = new FillInQuestionAnswer
                    {
                        AnswerID = 0,
                        AnswerText = source.FillInAnswer,
                        IsCorrect = true
                    }
                };

                (result.Details as FillInQuestionDetails).CorrectAnswer.FillInQuestionDetails = (FillInQuestionDetails)result.Details;
            }

            return result;
        }
    }
}