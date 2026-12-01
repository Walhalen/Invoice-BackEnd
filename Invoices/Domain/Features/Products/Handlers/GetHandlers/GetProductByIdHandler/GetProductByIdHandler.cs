using Domain.Features.IncomingInvoices.Dtos;
using Domain.Features.Products.DtoS;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Domain.Features.Products.Handlers.GetHandlers.GetProductByIdHandler;

public class GetProductByIdHandler : IRequestHandler<GetProductByIdRequest, ProductDetailDto?>
{
    private readonly AppDbContext _db;

    public GetProductByIdHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ProductDetailDto?> Handle(GetProductByIdRequest request, CancellationToken cancellationToken)
    {
        var product = await _db.Products
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product is null)
        {
            return null;
        }

        return new ProductDetailDto(
            product.Id,
            product.Code,
            product.Name,
            product.IndexCode,
            product.Brand,
            product.GroupName,
            product.LastPurchasePrice,
            product.LastVatRate,
            product.QuantityOnHand,
            product.Supplier is null ? null : new SupplierSummaryDto(product.Supplier.Id, product.Supplier.Code, product.Supplier.Name));
    }
}
