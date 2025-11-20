using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Lab04.Features.Products.Validation
{
    public class ValidSKUAttribute : ValidationAttribute, IClientModelValidator
    {
        private static readonly Regex SkuRegex =
            new(@"^[A-Za-z0-9\-]{5,20}$", RegexOptions.Compiled);

        public ValidSKUAttribute()
        {
            ErrorMessage = "SKU must be 5–20 characters, alphanumeric with optional hyphens.";
        }

      
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

          
            string sku = value.ToString()!.Replace(" ", "");

            if (!SkuRegex.IsMatch(sku))
            {
                return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }

        
        public void AddValidation(ClientModelValidationContext context)
        {
           
            MergeAttribute(context.Attributes, "data-val", "true");

            
            MergeAttribute(context.Attributes, "data-val-validsku", ErrorMessage);

           
            MergeAttribute(context.Attributes, "data-val-validsku-pattern", SkuRegex.ToString());
        }

        private bool MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (attributes.ContainsKey(key))
                return false;

            attributes.Add(key, value);
            return true;
        }
    }
}
