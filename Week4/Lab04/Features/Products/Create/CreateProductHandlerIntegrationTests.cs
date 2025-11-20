using System;
using System.Threading.Tasks;
using AutoMapper;
using FluentAssertions;
using FluentValidation;
using Lab04.Common.Logging;
using Lab04.Features.Products;
using Lab04.Features.Products.Create;
using Lab04.Features.Products.DTOs;
using Lab04.Features.Products.Mappings;
using Lab04.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Lab04.Tests.Features.Products.Create
{
    public class CreateProductHandlerIntegrationTests : IDisposable
    {
        private readonly ProductManagementContext _db;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        private readonly Mock<ILogger<CreateProductProfileHandler>> _handlerLoggerMock;
        private readonly CreateProductProfileHandler _handler;
        private readonly IValidator<CreateProductProfileRequest> _validator;

        public CreateProductHandlerIntegrationTests()
        {
          
            var options = new DbContextOptionsBuilder<ProductManagementContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _db = new ProductManagementContext(options);

            
            var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

            _cache = new MemoryCache(new MemoryCacheOptions());

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<AdvancedProductMappingProfile>();
                cfg.ConstructServicesUsing(type => Activator.CreateInstance(type)!);
            }, loggerFactory);

            _mapper = mapperConfig.CreateMapper();

          
            var validatorLoggerMock = new Mock<ILogger<CreateProductProfileValidator>>();
            _validator = new CreateProductProfileValidator(_db, validatorLoggerMock.Object);

            
            _handlerLoggerMock = new Mock<ILogger<CreateProductProfileHandler>>();

           
            _handler = new CreateProductProfileHandler(
                _db,
                _cache,
                _mapper,
                _handlerLoggerMock.Object,
                _validator);
        }

        public void Dispose()
        {
            _db?.Dispose();
            _cache?.Dispose();
        }

      
        [Fact]
        public async Task Handle_ValidElectronicsProductRequest_CreatesProductWithCorrectMappings()
        {
            
            var request = new CreateProductProfileRequest(
                Name: "Smart Ultra Pro Device",
                Brand: "Tech Brand",
                SKU: "ELEC-12345",
                Category: ProductCategory.Electronics,
                Price: 999.99m,
                ReleaseDate: DateTime.UtcNow.AddDays(-10), 
                ImageUrl: "https://example.com/device.jpg",
                StockQuantity: 5
            );

            var command = new CreateProductProfileCommand(request);

          
            var result = await _handler.Handle(command, default);

            
            result.Should().NotBeNull();

          
            result.CategoryDisplayName.Should().Be("Electronics & Technology");

            
            result.BrandInitials.Should().Be("TB");

            
            result.ProductAge.Should().Be("New Release");

            
            result.FormattedPrice.Should().NotBeNullOrWhiteSpace();
            char.IsDigit(result.FormattedPrice[0]).Should().BeFalse();

            
            result.AvailabilityStatus.Should().Be("Limited Stock");


          
            _handlerLoggerMock.VerifyLogCalledWithEventId(
                LogLevel.Information,
                LogEvents.ProductCreationStarted,
                Times.Once());
        }

     
        [Fact]
        public async Task Handle_DuplicateSKU_ThrowsException()
        {
            
            var existing = new Product
            {
                Id = Guid.NewGuid(),
                Name = "Existing Product",
                Brand = "Existing Brand",
                SKU = "DUPL-001",
                Category = ProductCategory.Home,
                Price = 50m,
                ReleaseDate = DateTime.UtcNow.AddMonths(-2),
                ImageUrl = "https://example.com/home1.jpg",
                StockQuantity = 5,
                CreatedAt = DateTime.UtcNow
            };

            _db.Products.Add(existing);
            await _db.SaveChangesAsync();

            
            var request = new CreateProductProfileRequest(
                Name: "New Product With Duplicate SKU",
                Brand: "Another Brand",
                SKU: "DUPL-001",
                Category: ProductCategory.Electronics,
                Price: 150m,
                ReleaseDate: DateTime.UtcNow.AddMonths(-1),
                ImageUrl: "https://example.com/elec2.jpg",
                StockQuantity: 3
            );

            var command = new CreateProductProfileCommand(request);

            
            Func<Task> act = async () => await _handler.Handle(command, default);

            
            var ex = await act.Should().ThrowAsync<FluentValidation.ValidationException>();
            ex.And.Message.Should().Contain("SKU");
        }

        
        [Fact]
        public async Task Handle_HomeProductRequest_AppliesDiscountAndConditionalMapping()
        {
          
            var request = new CreateProductProfileRequest(
                Name: "Comfort Sofa",
                Brand: "HomeStyle",
                SKU: "HOME-777",
                Category: ProductCategory.Home,
                Price: 100m,  // original price
                ReleaseDate: DateTime.UtcNow.AddMonths(-8),
                ImageUrl: "https://example.com/sofa.jpg",
                StockQuantity: 4
            );

            var command = new CreateProductProfileCommand(request);

         
            var result = await _handler.Handle(command, default);

         

           
            result.CategoryDisplayName.Should().Be("Home & Garden");

           
            result.Price.Should().Be(90m);

            
            result.ImageUrl.Should().BeNull();
        }
    }

   
    internal static class LoggerMoqExtensions
    {
        public static void VerifyLogCalledWithEventId<T>(
            this Mock<ILogger<T>> loggerMock,
            LogLevel level,
            int eventId,
            Times times)
        {
            loggerMock.Verify(
                x => x.Log(
                    level,
                    It.Is<EventId>(e => e.Id == eventId),
                    It.Is<It.IsAnyType>((v, _) => true),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                times);
        }
    }
}
