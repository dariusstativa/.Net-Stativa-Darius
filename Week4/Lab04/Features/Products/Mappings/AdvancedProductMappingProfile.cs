using AutoMapper;
using Lab04.Features.Products;
using Lab04.Features.Products.DTOs;
using Lab04.Features.Products.Mappings.Resolvers;

namespace Lab04.Features.Products.Mappings;

public class AdvancedProductMappingProfile : Profile
{
    public AdvancedProductMappingProfile()
    {
        
        CreateMap<Product, ProductProfileDto>()
            .ForMember(dest => dest.CategoryDisplayName,
                opt => opt.MapFrom<CategoryDisplayResolver>())

            .ForMember(dest => dest.FormattedPrice,
                opt => opt.MapFrom<PriceFormatterResolver>())

            .ForMember(dest => dest.ProductAge,
                opt => opt.MapFrom<ProductAgeResolver>())

            .ForMember(dest => dest.BrandInitials,
                opt => opt.MapFrom<BrandInitialsResolver>())

            .ForMember(dest => dest.AvailabilityStatus,
                opt => opt.MapFrom<AvailabilityStatusResolver>())

           
            .ForMember(dest => dest.ImageUrl,
                opt => opt.MapFrom(src =>
                    src.Category == ProductCategory.Home
                        ? null                     
                        : src.ImageUrl))           

           
            .ForMember(dest => dest.Price,
                opt => opt.MapFrom(src =>
                    src.Category == ProductCategory.Home
                        ? src.Price * 0.9m         
                        : src.Price));            


        CreateMap<CreateProductProfileRequest, Product>()
            .ConstructUsing(src => new Product
            {
                Id = Guid.NewGuid(),
                Name = src.Name,
                Brand = src.Brand,
                SKU = src.SKU,
                Category = src.Category,
                Price = src.Price,
                ReleaseDate = src.ReleaseDate,
                ImageUrl = src.ImageUrl,
                StockQuantity = src.StockQuantity,
                CreatedAt = DateTime.UtcNow
            });

    }
}