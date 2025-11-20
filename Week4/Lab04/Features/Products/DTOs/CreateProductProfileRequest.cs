using Lab04.Features.Products.Validation;

namespace Lab04.Features.Products.DTOs;

public record CreateProductProfileRequest(
    string Name,
    string Brand,

    [property: ValidSKU]
    string SKU,

    [property: ProductCategory(
        ProductCategory.Electronics,
        ProductCategory.Clothing,
        ProductCategory.Books,
        ProductCategory.Home)]
    ProductCategory Category,

    [property: PriceRange(0.01, 10000.0)] decimal Price,
    DateTime ReleaseDate,
    string? ImageUrl,
    int StockQuantity = 1
);