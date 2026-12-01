using Domain.Features.IncomingInvoices.Dtos;

namespace Domain.Features.Products.DtoS;

public record ProductDetailDto(
    int Id,
    string Code,
    string Name,
    string? IndexCode,
    string? Brand,
    string? GroupName,
    decimal LastPurchasePrice,
    decimal LastVatRate,
    decimal QuantityOnHand,
    SupplierSummaryDto? Supplier);
