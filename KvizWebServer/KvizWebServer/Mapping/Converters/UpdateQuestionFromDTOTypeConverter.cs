using AutoMapper;
using KvizWebServer.DTO.Answer.Request;
using KvizWebServer.DTO.QuizQuestion.Request;
using KvizWebServer.Enums;
using KvizWebServer.Exceptions;
using KvizWebServer.Mapping.ConversionModels;
using KvizWebServer.Models.Quizzes.Answer;
using KvizWebServer.Models.Quizzes.Details;
using System.Linq;

namespace KvizWebServer.Mapping.Converters
{
    public class UpdateQuestionFromDTOTypeConverter : ITypeConverter<UpdateQuestionDTO, QuestionConversionHelper>
    {
        public QuestionConversionHelper Convert(UpdateQuestionDTO source, QuestionConversionHelper destination, ResolutionContext context)
        {
            if (destination.Info == null || destination.Details == null)
            {
                return null;
            }

            QuizQuestionType questionType = destination.Info.QuestionDetailsType;

            destination.Info.Text = source.Text ?? destination.Info.Text;
            destination.Info.QuestionCategoryID = source.QuestionCategoryID ?? destination.Info.QuestionCategoryID;

            if (QuizQuestionType.SingleChoice == questionType)
            {
                if (source.Answers != null)
                {
                    if (source.Answers.Count > 4)
                        throw new BadRequestException("SingleChoiceQuestion can have at most 4 answers.");

                    if (source.Answers.Any(a => a.AnswerID == 0))
                        throw new BadRequestException("Answer.ID cannot be null or zero.");

                    foreach (UpdateAnswerDTO answer in source.Answers)
                    {
                        if (!(destination.Details as SingleChoiceQuestionDetails).Answers.Any(a => a.AnswerID == answer.AnswerID))
                        {
                            throw new BadRequestException($"All the answer must be part of the definied question");
                        }
                    }

                    foreach (UpdateAnswerDTO answer in source.Answers)
                    {
                        SingleChoiceQuestionAnswer toUpdate = (destination.Details as SingleChoiceQuestionDetails).Answers.FirstOrDefault(a => a.AnswerID == answer.AnswerID);

                        if (answer.AnswerText != null && answer.AnswerText.Length > 3)
                        {
                            toUpdate.AnswerText = answer.AnswerText;
                        }

                        if (answer.IsCorrect != null && answer.IsCorrect.Value)
                        {
                            toUpdate.IsCorrect = (bool)answer.IsCorrect;
                        }
                    }

                    int trueAnswers = 0;

                    foreach (SingleChoiceQuestionAnswer answer in (destination.Details as SingleChoiceQuestionDetails).Answers)
                    {
                        if (answer.IsCorrect)
                        {
                            trueAnswers++;
                        }
                    }

                    if (trueAnswers != 1)
                    {
                        throw new BadRequestException("The SingleChoiceQuestion must have only 1 true answer");
                    }
                }
            }
            else if (QuizQuestionType.MultipleChoice == questionType)
            {
                if (source.Answers != null)
                {
                    if (source.Answers.Count > 4)
                        throw new BadRequestException("MultipleChoiceQuestion can have at most 4 answers.");

                    if (source.Answers.Any(a => a.AnswerID == 0))
                        throw new BadRequestException("Answer.ID cannot be left out.");

                    foreach (UpdateAnswerDTO answer in source.Answers)
                    {
                        if (!(destination.Details as MultipleChoiceQuestionDetails).Answers.Any(a => a.AnswerID == answer.AnswerID))
                        {
                            throw new BadRequestException($"All the answer must be part of the definied question");
                        }
                    }

                    foreach (UpdateAnswerDTO answer in source.Answers)
                    {
                        MultipleChoiceQuestionAnswer toUpdate = (destination.Details as MultipleChoiceQuestionDetails).Answers.FirstOrDefault(a => a.AnswerID == answer.AnswerID);

                        if (answer.AnswerText != null && answer.AnswerText.Length > 3)
                        {
                            toUpdate.AnswerText = answer.AnswerText;
                        }

                        if (answer.IsCorrect != null && answer.IsCorrect.Value)
                        {
                            toUpdate.IsCorrect = (bool)answer.IsCorrect;
                        }
                    }

                    int trueAnswers = 0;

                    foreach (MultipleChoiceQuestionAnswer answer in (destination.Details as MultipleChoiceQuestionDetails).Answers)
                    {
                        if (answer.IsCorrect)
                        {
                            trueAnswers++;
                        }
                    }

                    if (trueAnswers < 2)
                    {
                        throw new BadRequestException("The MultipleChoice question must have 2 or more true answer");
                    }
                }
            }
            else if (QuizQuestionType.TrueFalse == questionType)
            {
                if (source.AnswerID != null && source.TrueFalseAnswer != null)
                {
                    if (source.AnswerID != (destination.Details as TrueFalseQuestionDetails).CorrectAnswer.AnswerID)
                    {
                        throw new BadRequestException("The provided AnswerID doesnt belongs to the provided question");
                    }

                     (destination.Details as TrueFalseQuestionDetails).CorrectAnswer.IsCorrect = (bool)source.TrueFalseAnswer;

                    if ((bool)source.TrueFalseAnswer)
                    {
                        (destination.Details as TrueFalseQuestionDetails).CorrectAnswer.AnswerText = "True";
                    }
                    else
                    {
                        (destination.Details as TrueFalseQuestionDetails).CorrectAnswer.AnswerText = "False";
                    }
                }
            }
            else if (QuizQuestionType.FillIn == questionType)
            {
                if (source.FillInAnswer != null && source.AnswerID != null)
                {
                    if (source.AnswerID != (destination.Details as FillInQuestionDetails).CorrectAnswer.AnswerID)
                    {
                        throw new BadRequestException("The provided AnswerID doesnt belongs to the provided question");
                    }

                    (destination.Details as FillInQuestionDetails).CorrectAnswer.AnswerText = source.FillInAnswer;
                }
            }
            return destination;
        }
    }
}