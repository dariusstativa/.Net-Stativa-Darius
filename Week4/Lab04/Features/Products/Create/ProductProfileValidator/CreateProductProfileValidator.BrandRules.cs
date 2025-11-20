
using FluentValidation;

namespace Lab04.Features.Products.Create;

public partial class CreateProductProfileValidator
{
    private void ConfigureBrandRules()
    {
        RuleFor(x => x.Brand)
            .NotEmpty()
            .WithMessage("Brand is required.")
            .MinimumLength(2)
            .MaximumLength(100)
            .WithMessage("Brand must be between 2 and 100 characters.")
            .Must(BeValidBrandName)
            .WithMessage("Brand contains invalid characters.");
    }
}