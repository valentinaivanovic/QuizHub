using System;
using System.ComponentModel.DataAnnotations;

namespace KvizWebServer.ValidationAttributes
{
    public class MinTimeSpanAttribute : ValidationAttribute
    {
        private readonly TimeSpan _min;

        public MinTimeSpanAttribute(int hours = 0, int minutes = 0, int seconds = 0)
        {
            _min = new TimeSpan(hours, minutes, seconds);
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is TimeSpan ts)
            {
                if (ts < _min)
                    return new ValidationResult($"Time must be at least {_min}.");
            }

            return ValidationResult.Success;
        }
    }
}
