using System;
using System.Globalization;
using System.Windows.Controls;
using System.Text.RegularExpressions;

namespace PSCalculator.Behaviors
{
    public class NumberValidationRule: ValidationRule
    {
        private static readonly Regex _regex = new Regex(@"^(\d+(\.\d+)?)?$");

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
                return ValidationResult.ValidResult;

            if (!_regex.IsMatch(value.ToString()!))
                return new ValidationResult(false, "Invalid number.");

            return ValidationResult.ValidResult;
        }
    }
}
