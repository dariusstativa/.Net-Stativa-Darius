using AutoMapper;
using Lab04.Features.Products.DTOs;

namespace Lab04.Features.Products.Mappings.Resolvers;

public class ProductAgeResolver : IValueResolver<Product, ProductProfileDto, string>
{
    public string Resolve(Product src, ProductProfileDto dest, string destMember, ResolutionContext context)
    {
        var days = (DateTime.UtcNow - src.ReleaseDate).TotalDays;

        if (days < 30)
            return "New Release";

        if (days < 365)
            return $"{(int)(days / 30)} months old";

        if (days < 1825) 
            return $"{(int)(days / 365)} years old";

        if ((int)days == 1825)
            return "Classic";

        return $"{(int)(days / 365)} years old";
    }
}