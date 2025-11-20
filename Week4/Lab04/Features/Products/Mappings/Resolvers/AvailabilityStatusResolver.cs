using AutoMapper;
using Lab04.Features.Products.DTOs;

namespace Lab04.Features.Products.Mappings.Resolvers;

public class AvailabilityStatusResolver : IValueResolver<Product, ProductProfileDto, string>
{
    public string Resolve(Product src, ProductProfileDto dest, string destMember, ResolutionContext context)
    {
        
        if (!src.IsAvailable)
            return "Out of Stock";

        if (src.StockQuantity == 0)
            return "Unavailable";

        if (src.StockQuantity == 1)
            return "Last Item";

        if (src.StockQuantity <= 5)
            return "Limited Stock";

        return "In Stock";
    }
}