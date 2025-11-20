using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Lab04.Features.Products; 

namespace Lab04.Features.Products.Validation
{
    public class ProductCategoryAttribute : ValidationAttribute
    {
        private readonly ProductCategory[] _allowedCategories;

        public ProductCategoryAttribute(params ProductCategory[] allowedCategories)
        {
            _allowedCategories = allowedCategories ?? Array.Empty<ProductCategory>();
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
           
            if (value is null)
                return ValidationResult.Success;

            if (value is not ProductCategory category)
            {
                return new ValidationResult("Invalid category value.");
            }

           
            if (_allowedCategories.Length == 0 || _allowedCategories.Contains(category))
            {
                return ValidationResult.Success;
            }

            var allowedList = string.Join(", ", _allowedCategories);
            var message = ErrorMessage ?? $"Category must be one of: {allowedList}.";

            return new ValidationResult(message);
        }
    }
}