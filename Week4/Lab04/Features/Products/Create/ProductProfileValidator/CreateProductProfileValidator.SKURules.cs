
using FluentValidation;

namespace Lab04.Features.Products.Create;

public partial class CreateProductProfileValidator
{
    private void ConfigureSkuRules()
    {
        RuleFor(x => x.SKU)
            .NotEmpty()
            .WithMessage("SKU is required.")
            .Must(BeValidSKU)
            .WithMessage("SKU must be 5–20 characters, alphanumeric with optional hyphens.")
            .MustAsync(BeUniqueSKU)
            .WithMessage("A product with this SKU already exists.");
    }
}