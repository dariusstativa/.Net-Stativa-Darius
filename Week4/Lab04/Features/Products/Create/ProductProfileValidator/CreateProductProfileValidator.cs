
using System;
using FluentValidation;
using Lab04.Features.Products.DTOs;
using Lab04.Features.Products;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using ApplicationContext = Lab04.Persistence.ProductManagementContext;

namespace Lab04.Features.Products.Create;

public partial class CreateProductProfileValidator 
    : AbstractValidator<CreateProductProfileRequest>
{
    private readonly ApplicationContext _db;
    private readonly ILogger<CreateProductProfileValidator> _logger;

    public CreateProductProfileValidator(
        ApplicationContext db,
        ILogger<CreateProductProfileValidator> logger)
    {
        _db = db;
        _logger = logger;

        ConfigureNameRules();
        ConfigureBrandRules();
        ConfigureSkuRules();
        ConfigureCoreRules();  
        ConfigureImageRules();
        ConfigureBusinessRules();
        ConfigureConditionalRules();
    }
}