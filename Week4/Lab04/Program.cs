using FluentValidation;
using Lab04.Features.Products.Create;
using Lab04.Features.Products.Mappings;
using Lab04.Features.Products.Mappings.Resolvers;
using Lab04.Middleware;
using Lab04.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddLogging();


builder.Services.AddDbContext<ProductManagementContext>(options =>
{
    options.UseSqlite("Data Source=products.db");
});


builder.Services.AddMemoryCache();


builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<AdvancedProductMappingProfile>();
});
builder.Services.AddTransient<CategoryDisplayResolver>();
builder.Services.AddTransient<PriceFormatterResolver>();
builder.Services.AddTransient<ProductAgeResolver>();
builder.Services.AddTransient<BrandInitialsResolver>();
builder.Services.AddTransient<AvailabilityStatusResolver>();


builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblyContaining<CreateProductProfileHandler>());


builder.Services.AddScoped<CreateProductProfileValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductProfileValidator>();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProductManagementContext>();
    
    db.Database.EnsureCreated();   
}


app.UseHttpsRedirection();
app.UseMiddleware<CorrelationMiddleware>();
app.UseMiddleware<CorrelationIdMiddleware>();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.MapCreateProductProfileEndpoint();

app.Run();
