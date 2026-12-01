using Domain.Features.Products.DtoS;
using MediatR;

namespace Domain.Features.Products.Handlers.GetHandlers.GetProductByIdHandler;

public record GetProductByIdRequest(int Id) : IRequest<ProductDetailDto?>;
