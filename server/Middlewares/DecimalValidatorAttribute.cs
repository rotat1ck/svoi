using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Svoi.API.Middlewares {
    public class DecimalValidatorAttribute : ValidationAttribute {
        public int Total;
        public int Scale;

        public DecimalValidatorAttribute(int ints, int scale) {
            Total = ints;
            Scale = scale;
            ErrorMessage = $"Ошибка валидации, значение должно иметь не более {scale} цифр после запятой";
        }

        protected override ValidationResult? IsValid(object value, ValidationContext validationContext) {
            if (value == null) return ValidationResult.Success;

            if (decimal.TryParse(value.ToString(), out decimal dec)) {
                string[] parts = dec.ToString(CultureInfo.InvariantCulture).Split('.');
                int integerDigits = parts[0].Replace("-", "").Length;
                int decimalDigits = parts.Length > 1 ? parts[1].Length : 0;
                int totalDigits = integerDigits + decimalDigits;
                if (totalDigits > Total || decimalDigits > Scale) {
                    return new ValidationResult(ErrorMessage);
                }
            } else {
                return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }
    }
}
