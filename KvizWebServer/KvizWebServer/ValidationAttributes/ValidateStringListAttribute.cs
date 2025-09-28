using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KvizWebServer.ValidationAttributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class ValidateStringListAttribute : ValidationAttribute
    {
        private readonly int _min;
        private readonly int _max;

        public ValidateStringListAttribute(int min, int max)
        {
            _min = min;
            _max = max;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var list = value as IEnumerable<string>;

            if (list != null)
            {
                foreach (var str in list)
                {
                    if (string.IsNullOrWhiteSpace(str) || str.Length < _min || str.Length > _max)
                        return new ValidationResult($"Each element must be between {_min} and {_max} characters.");
                }
            }

            return ValidationResult.Success;
        }
    }
}
