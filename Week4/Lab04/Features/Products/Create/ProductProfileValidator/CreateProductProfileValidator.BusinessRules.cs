
using FluentValidation;

namespace Lab04.Features.Products.Create;

public partial class CreateProductProfileValidator
{
    private void ConfigureBusinessRules()
    {
        RuleFor(x => x)
            .MustAsync(PassBusinessRules)
            .WithMessage("Product does not satisfy all business rules.");
    }
}