using System;
using System.ComponentModel.DataAnnotations;

namespace KvizWebServer.ValidationAttributes
{
    public class EnumValueValidationAttribute : ValidationAttribute
    {
        private readonly Type _enumType;

        public EnumValueValidationAttribute(Type enumType)
        {
            _enumType = enumType;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (!Enum.IsDefined(_enumType, value))
            {
                return new ValidationResult($"{value} is not a valid {_enumType.Name}.");
            }

            return ValidationResult.Success;
        }
    }
}