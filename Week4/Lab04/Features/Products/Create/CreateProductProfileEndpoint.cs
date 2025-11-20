using Lab04.Features.Products.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Lab04.Features.Products.Create;

public static class CreateProductProfileEndpoint
{
    public static void MapCreateProductProfileEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/products", async (
            [FromBody] CreateProductProfileRequest request,
            IMediator mediator) =>
        {
            var dto = await mediator.Send(new CreateProductProfileCommand(request));
            return Results.Created($"/products/{dto.Id}", dto);
        });
    }
}