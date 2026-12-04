namespace Domain.Features.Products.DtoS;

public record ProductStockMovementDto(
    int Id,
    DateTime MovementDate,
    DateTime CreatedAt,
    string Reason,
    decimal QuantityChange,
    decimal? BalanceAfter,
    string? Note,
    string? InvoiceNumber,
    string? CreditNoteNumber,
    string? OutgoingInvoiceNumber);
