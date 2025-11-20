
using FluentValidation;

namespace Lab04.Features.Products.Create;

public partial class CreateProductProfileValidator
{
    private void ConfigureImageRules()
    {
        When(x => !string.IsNullOrWhiteSpace(x.ImageUrl), () =>
        {
            RuleFor(x => x.ImageUrl!)
                .Must(BeValidImageUrl)
                .WithMessage("ImageUrl must be a valid HTTP/HTTPS image URL.");
        });
    }
}