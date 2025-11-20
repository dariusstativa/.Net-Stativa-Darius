
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Lab04.Features.Products;
using Lab04.Features.Products.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Lab04.Features.Products.Create;

public partial class CreateProductProfileValidator
{
   
    private static readonly string[] InappropriateWords =
    {
        "sex", "drugs", "violence" 
    };

    private static readonly string[] RestrictedHomeWords =
    {
        "weapon", "explosive", "toxic" 
    };

    

   
    private bool BeValidName(string name)
    {
        var lower = name.ToLowerInvariant();

        bool ok = !InappropriateWords.Any(w => lower.Contains(w));
        if (!ok)
        {
            _logger.LogWarning(
                "Name validation failed due to inappropriate content. Name={Name}",
                name);
        }

        return ok;
    }

   
    private async Task<bool> BeUniqueName(CreateProductProfileRequest request, string name, CancellationToken ct)
    {
        _logger.LogInformation(
            "Checking uniqueness for product name '{Name}' under brand '{Brand}'",
            request.Name, request.Brand);

        bool exists = await _db.Products
            .AnyAsync(p => p.Name == name && p.Brand == request.Brand, ct);

        if (exists)
        {
            _logger.LogWarning(
                "Name uniqueness check FAILED for Name={Name}, Brand={Brand}",
                name, request.Brand);
        }

        return !exists;
    }

    
    private Task<bool> BeUniqueName(string name, CreateProductProfileRequest request, CancellationToken ct)
        => BeUniqueName(request, name, ct);

   
    private bool BeValidBrandName(string brand)
    {
        
        var regex = new Regex(@"^[\p{L}\d\s\-'\.]+$");
        bool ok = regex.IsMatch(brand);

        if (!ok)
        {
            _logger.LogWarning("Brand name contains invalid characters. Brand={Brand}", brand);
        }

        return ok;
    }

    
    private bool BeValidSKU(string sku)
    {
        
        var regex = new Regex(@"^[A-Za-z0-9\-]{5,20}$");
        bool ok = regex.IsMatch(sku);

        if (!ok)
        {
            _logger.LogWarning("SKU format invalid. SKU={SKU}", sku);
        }

        return ok;
    }

   
    private async Task<bool> BeUniqueSKU(string sku, CancellationToken ct)
    {
        _logger.LogInformation("Checking SKU uniqueness for {SKU}", sku);

        bool exists = await _db.Products.AnyAsync(p => p.SKU == sku, ct);

        if (exists)
        {
            _logger.LogWarning("SKU uniqueness FAILED for {SKU}", sku);
        }

        return !exists;
    }

   
    private bool BeValidImageUrl(string imageUrl)
    {
        if (!Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri))
            return false;

        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            return false;

        var path = uri.AbsolutePath.ToLowerInvariant();
        var validExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        bool ok = validExtensions.Any(ext => path.EndsWith(ext));

        if (!ok)
        {
            _logger.LogWarning("ImageUrl has invalid extension or format. Url={Url}", imageUrl);
        }

        return ok;
    }
    private bool BeAppropriateForHome(string name)
    {
        var lower = name.ToLowerInvariant();
        return !RestrictedHomeWords.Any(word => lower.Contains(word));
    }
    private bool BeReleasedWithinLast5Years(DateTime date)
    {
        return date >= DateTime.UtcNow.AddYears(-5);
    }
    private async Task<bool> PassBusinessRules(CreateProductProfileRequest request, CancellationToken ct)
    {
        bool allOk = true;

        
        var today = DateTime.UtcNow.Date;
        int todaysCount = await _db.Products
            .CountAsync(p => p.CreatedAt.Date == today, ct);

        if (todaysCount >= 500)
        {
            _logger.LogWarning(
                "Business Rule 1 FAILED: Daily product limit exceeded. Count={Count}",
                todaysCount);
            allOk = false;
        }

        
        if (request.Category == ProductCategory.Electronics && request.Price < 50m)
        {
            _logger.LogWarning(
                "Business Rule 2 FAILED: Electronics product price too low. Price={Price}",
                request.Price);
            allOk = false;
        }

        
        if (request.Category == ProductCategory.Home)
        {
            var lowerName = request.Name.ToLowerInvariant();
            if (RestrictedHomeWords.Any(w => lowerName.Contains(w)))
            {
                _logger.LogWarning(
                    "Business Rule 3 FAILED: Home product name contains restricted content. Name={Name}",
                    request.Name);
                allOk = false;
            }
        }

        
        if (request.Price > 500m && request.StockQuantity > 10)
        {
            _logger.LogWarning(
                "Business Rule 4 FAILED: High-value product stock too high. Price={Price}, Stock={Stock}",
                request.Price, request.StockQuantity);
            allOk = false;
        }

        if (!allOk)
        {
            _logger.LogInformation(
                "Business rules validation FAILED for product Name={Name}, SKU={SKU}, Category={Category}",
                request.Name, request.SKU, request.Category);
        }
        else
        {
            _logger.LogInformation(
                "All business rules PASSED for product Name={Name}, SKU={SKU}",
                request.Name, request.SKU);
        }

        return allOk;
    }
}
