namespace Domain.Features.CreditNotes.DtoS;

public record ReturnableInvoiceLineDto(
    int InvoiceItemId,
    int? ProductId,
    string ProductName,
    decimal Quantity,
    decimal AlreadyReturned,
    decimal Remaining,
    decimal UnitPrice,
    decimal VatRate);
