using Lab04.Features.Products.DTOs;
using MediatR;

namespace Lab04.Features.Products.Create;

public record CreateProductProfileCommand(CreateProductProfileRequest Request)
    : IRequest<ProductProfileDto>;