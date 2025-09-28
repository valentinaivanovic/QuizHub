using KvizWebServer.DTO.QuizQuestion.Request;
using KvizWebServer.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace KvizWebServer.ValidationAttributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class ValidateQuestionCreationAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var question = value as CreateQuestionDTO;

            if (question == null)
                return ValidationResult.Success;

            switch (question.Type)
            {
                case QuizQuestionType.SingleChoice:

                    if (question.Answers == null || question.Answers.Count != 4)
                        return new ValidationResult("Answers is required for SingleChoice type,with 4  answer.", new[] { nameof(question.Answers) });

                    if (question.Answers.Count(a => a.IsCorrect) != 1)
                        return new ValidationResult("SingleChoice must have exactly one correct answer.", new[] { nameof(question.Answers) });

                    break;

                case QuizQuestionType.MultipleChoice:

                    if (question.Answers == null || question.Answers.Count < 4)
                        return new ValidationResult("MultipleCorrectAnswers with atleast 4 answer are required for MultipleChoice type.", new[] { nameof(question.Answers) });

                    if (question.Answers.Count(a => a.IsCorrect) < 2)
                        return new ValidationResult("MultipleChoice must have at least 2 correct answers.", new[] { nameof(question.Answers) });

                    break;

                case QuizQuestionType.TrueFalse:

                    if (question.TrueFalseAnswer == null)
                        return new ValidationResult("TrueFalseAnswer is required for TrueFalse type.", new[] { nameof(question.TrueFalseAnswer) });

                    break;

                case QuizQuestionType.FillIn:

                    if (question.FillInAnswer == null)
                        return new ValidationResult("FillInAnswer is required for FillIn type.", new[] { nameof(question.FillInAnswer) });

                    break;
                default:
                    return new ValidationResult("Unknown question type.", new[] { nameof(question.Type) });
            }

            return ValidationResult.Success;
        }
    }
}
