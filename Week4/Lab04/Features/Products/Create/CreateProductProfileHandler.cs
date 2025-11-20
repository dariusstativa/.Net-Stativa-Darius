using AutoMapper;
using FluentValidation;
using Lab04.Common.Logging;
using Lab04.Features.Products;
using Lab04.Features.Products.DTOs;
using Lab04.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Lab04.Features.Products.Create;

public class CreateProductProfileHandler 
    : IRequestHandler<CreateProductProfileCommand, ProductProfileDto>
{
    private readonly ProductManagementContext _db;
    private readonly IMemoryCache _cache;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateProductProfileHandler> _logger;
    private readonly IValidator<CreateProductProfileRequest> _validator;
    public CreateProductProfileHandler(
        ProductManagementContext db,
        IMemoryCache cache,
        IMapper mapper,
        ILogger<CreateProductProfileHandler> logger,
        IValidator<CreateProductProfileRequest> validator)
    {
        _db = db;
        _cache = cache;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }

    public async Task<ProductProfileDto> Handle(
        CreateProductProfileCommand command,
        CancellationToken cancellationToken)
    {
        var req = command.Request;
        await _validator.ValidateAndThrowAsync(req, cancellationToken);
        
        string operationId = Guid.NewGuid().ToString("N")[..8];

        
        var totalStart = DateTime.UtcNow;

        
        using var scope = _logger.BeginScope(new Dictionary<string, object>
        {
            ["OperationId"] = operationId,
            ["SKU"] = req.SKU,
            ["Category"] = req.Category,
            ["Name"] = req.Name
        });

        _logger.LogInformation(
            LogEvents.ProductCreationStarted,
            "Starting product creation | Name={Name} | Brand={Brand} | SKU={SKU} | Category={Category}",
            req.Name, req.Brand, req.SKU, req.Category
        );

        TimeSpan validationDuration = TimeSpan.Zero;
        TimeSpan dbDuration = TimeSpan.Zero;

        try
        {
            
            var validationStart = DateTime.UtcNow;

            
            _logger.LogInformation(
                LogEvents.SKUValidationPerformed,
                "Validating SKU uniqueness for SKU={SKU}",
                req.SKU);

            bool skuExists = await _db.Products.AnyAsync(
                p => p.SKU == req.SKU,
                cancellationToken
            );

            if (skuExists)
            {
                _logger.LogWarning(
                    LogEvents.ProductValidationFailed,
                    "SKU validation FAILED for SKU={SKU}",
                    req.SKU
                );

                validationDuration = DateTime.UtcNow - validationStart;

               
                _logger.LogProductCreationMetrics(new ProductCreationMetrics(
                    OperationId: operationId,
                    ProductName: req.Name,
                    SKU: req.SKU,
                    Category: req.Category,
                    ValidationDuration: validationDuration,
                    DatabaseSaveDuration: TimeSpan.Zero,
                    TotalDuration: DateTime.UtcNow - totalStart,
                    Success: false,
                    ErrorReason: "SKU already exists"
                ));

                throw new InvalidOperationException($"A product with SKU '{req.SKU}' already exists.");
            }

            
            _logger.LogInformation(
                LogEvents.StockValidationPerformed,
                "Stock validation performed | Stock={StockQuantity}",
                req.StockQuantity
            );

            validationDuration = DateTime.UtcNow - validationStart;


           
            var dbStart = DateTime.UtcNow;

            _logger.LogInformation(
                LogEvents.DatabaseOperationStarted,
                "Saving product to database..."
            );

            var product = _mapper.Map<Product>(req);

            _db.Products.Add(product);
            await _db.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                LogEvents.DatabaseOperationCompleted,
                "Database save completed | ProductId={ProductId}",
                product.Id
            );

            dbDuration = DateTime.UtcNow - dbStart;


            
            _cache.Remove("all_products");
            _logger.LogInformation(
                LogEvents.CacheOperationPerformed,
                "Cache invalidated for key 'all_products'"
            );


           
            var totalDuration = DateTime.UtcNow - totalStart;

            _logger.LogProductCreationMetrics(new ProductCreationMetrics(
                OperationId: operationId,
                ProductName: product.Name,
                SKU: product.SKU,
                Category: product.Category,
                ValidationDuration: validationDuration,
                DatabaseSaveDuration: dbDuration,
                TotalDuration: totalDuration,
                Success: true
            ));

            return _mapper.Map<ProductProfileDto>(product);
        }
        catch (Exception ex)
        {
            
            _logger.LogError(ex,
                "Product creation failed | Name={Name} | SKU={SKU} | Category={Category}",
                req.Name, req.SKU, req.Category);

            _logger.LogProductCreationMetrics(new ProductCreationMetrics(
                OperationId: operationId,
                ProductName: req.Name,
                SKU: req.SKU,
                Category: req.Category,
                ValidationDuration: validationDuration,
                DatabaseSaveDuration: dbDuration,
                TotalDuration: DateTime.UtcNow - totalStart,
                Success: false,
                ErrorReason: ex.Message
            ));

            throw; 
        }
    }
}
