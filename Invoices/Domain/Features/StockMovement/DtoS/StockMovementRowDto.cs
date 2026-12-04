namespace Domain.Features.StockMovements.DtoS;

public record StockMovementRowDto(
    int Id,
    int? ProductId,
    DateTime MovementDate,
    DateTime CreatedAt,
    string ProductName,
    string ProductCode,
    string Reason,
    decimal QuantityChange,
    decimal? BalanceAfter,
    string? Note,
    string? InvoiceNumber,
    string? CreditNoteNumber,
    string? OutgoingInvoiceNumber);
