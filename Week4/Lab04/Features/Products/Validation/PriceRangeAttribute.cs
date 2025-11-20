using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Lab04.Features.Products.Validation
{
    public class PriceRangeAttribute : ValidationAttribute
    {
        private readonly decimal _min;
        private readonly decimal _max;

        public PriceRangeAttribute(double min, double max)
        {
            _min = (decimal)min;
            _max = (decimal)max;

 
            var minStr = _min.ToString("C2", CultureInfo.CurrentCulture);
            var maxStr = _max.ToString("C2", CultureInfo.CurrentCulture);
            ErrorMessage = $"Price must be between {minStr} and {maxStr}.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
                return ValidationResult.Success; 

            if (value is not decimal price)
                return new ValidationResult("Invalid price value.");

            if (price < _min || price > _max)
            {
               
                var minStr = _min.ToString("C2", CultureInfo.CurrentCulture);
                var maxStr = _max.ToString("C2", CultureInfo.CurrentCulture);
                var msg = ErrorMessage ?? $"Price must be between {minStr} and {maxStr}.";

                return new ValidationResult(msg);
            }

            return ValidationResult.Success;
        }
    }
}