using Domain.Features.Products.DtoS;
using MediatR;

namespace Domain.Features.Products.Handlers.GetHandlers.GetProductStockMovementsHandler;

public record GetProductStockMovementsRequest(int ProductId) : IRequest<List<ProductStockMovementDto>>;
