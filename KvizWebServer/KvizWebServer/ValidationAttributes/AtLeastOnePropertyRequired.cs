using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace KvizWebServer.ValidationAttributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class AtLeastOnePropertyRequiredAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return new ValidationResult("Object cannot be null.");

            var type = value.GetType();
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            bool anySet = properties.Any(prop =>
            {
                var propValue = prop.GetValue(value);
                var propType = prop.PropertyType;

                if (propType == typeof(string))
                {
                    return !string.IsNullOrWhiteSpace((string)propValue);
                }

                if (typeof(System.Collections.IEnumerable).IsAssignableFrom(propType) && propType != typeof(string))
                {
                    var enumerable = propValue as System.Collections.IEnumerable;
                    return enumerable != null && enumerable.Cast<object>().Any();
                }

                if (propType.IsValueType)
                {
                    var underlyingType = Nullable.GetUnderlyingType(propType);
                    if (underlyingType != null)
                    {
                        return propValue != null;
                    }
                }

                return propValue != null;
            });

            if (!anySet)
            {
                return new ValidationResult(ErrorMessage ?? "At least one property must be provided.");
            }

            return ValidationResult.Success;
        }
    }
}
