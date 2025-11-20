using AutoMapper;
using Lab04.Features.Products.DTOs;

namespace Lab04.Features.Products.Mappings.Resolvers;

public class BrandInitialsResolver : IValueResolver<Product, ProductProfileDto, string>
{
    public string Resolve(Product src, ProductProfileDto dest, string destMember, ResolutionContext context)
    {
        if (string.IsNullOrWhiteSpace(src.Brand))
            return "?";

        var parts = src.Brand.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 1)
            return parts[0][0].ToString().ToUpper();

        
        return $"{char.ToUpper(parts.First()[0])}{char.ToUpper(parts.Last()[0])}";
    }
}