using FluentValidation;
using System;
using FluentValidation;

namespace Lab04.Features.Products.Create;

public partial class CreateProductProfileValidator
{
    private void ConfigureCoreRules()
    {
        
        RuleFor(x => x.Category)
            .IsInEnum()
            .WithMessage("Invalid product category.");

        
        RuleFor(x => x.Price)
            .GreaterThan(0m)
            .WithMessage("Price must be greater than 0.")
            .LessThan(10_000m)
            .WithMessage("Price must be less than 10,000.");

        
        RuleFor(x => x.ReleaseDate)
            .Must(d => d <= DateTime.UtcNow)
            .WithMessage("Release date cannot be in the future.")
            .Must(d => d.Year >= 1900)
            .WithMessage("Release date cannot be before year 1900.");

        
        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Stock quantity cannot be negative.")
            .LessThanOrEqualTo(100_000)
            .WithMessage("Stock quantity cannot exceed 100,000.");
    }
}