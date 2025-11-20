using AutoMapper;
using Lab04.Features.Products.DTOs;

namespace Lab04.Features.Products.Mappings.Resolvers;

public class PriceFormatterResolver 
    : IValueResolver<Product, ProductProfileDto, string>
{
    public string Resolve(Product src, ProductProfileDto dest, string destMember, ResolutionContext context)
    {
        
        return string.Format(System.Globalization.CultureInfo.GetCultureInfo("en-US"), 
            "{0:C}", src.Price);
    }
}