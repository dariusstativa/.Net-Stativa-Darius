
using FluentValidation;

namespace Lab04.Features.Products.Create;

public partial class CreateProductProfileValidator
{
    private void ConfigureNameRules()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Product name is required.")
            .MinimumLength(1)
            .MaximumLength(200)
            .WithMessage("Product name must be between 1 and 200 characters.")
            .Must(BeValidName)
            .WithMessage("Product name contains inappropriate content.")
            .MustAsync(BeUniqueName)
            .WithMessage("A product with the same name already exists for this brand.");
    }
}