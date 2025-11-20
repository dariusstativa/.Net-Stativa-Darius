using FluentValidation;

namespace Lab04.Features.Products.Create;

public partial class CreateProductProfileValidator
{
    private static readonly string[] TechnologyKeywords =
    {
        "tech", "smart", "digital", "wireless", "pro", "ultra", "bluetooth",
        "4k", "gaming", "electronic", "mobile", "ai", "robot"
    };

    private void ConfigureConditionalRules()
    {
       
        When(x => x.Category == ProductCategory.Electronics, () =>
        {
            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(50m)
                .WithMessage("Electronics must have a minimum price of $50.");

            RuleFor(x => x.Name)
                .Must(ContainTechnologyKeywords)
                .WithMessage("Electronics product name must include technology-related keywords.");

            RuleFor(x => x.ReleaseDate)
                .Must(BeReleasedWithinLast5Years)
                .WithMessage("Electronics must be released within the last 5 years.");
        });

       
        When(x => x.Category == ProductCategory.Home, () =>
        {
            RuleFor(x => x.Price)
                .LessThanOrEqualTo(200m)
                .WithMessage("Home products cannot exceed $200.");

            RuleFor(x => x.Name)
                .Must(BeAppropriateForHome)
                .WithMessage("Home product name contains restricted words.");
        });

        
        When(x => x.Category == ProductCategory.Clothing, () =>
        {
            RuleFor(x => x.Brand)
                .MinimumLength(3)
                .WithMessage("Clothing brands must have at least 3 characters.");
        });

        
        RuleFor(x => x.StockQuantity)
            .Must((req, stock) => !(req.Price > 100 && stock > 20))
            .WithMessage("Expensive products (>$100) must have limited stock (≤20 units).");

        
        RuleFor(x => x.ReleaseDate)
            .Must((req, date) =>
                req.Category != ProductCategory.Electronics ||
                BeReleasedWithinLast5Years(date))
            .WithMessage("Electronics must be released within last 5 years.");
    }

    private bool ContainTechnologyKeywords(string name)
    {
        var lower = name.ToLowerInvariant();
        return TechnologyKeywords.Any(k => lower.Contains(k));
    }
}
