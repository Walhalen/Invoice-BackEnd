namespace Domain.Features.CreditNotes.DtoS;

public record CreditNoteItemDto(
    int Id,
    int InvoiceItemId,
    string ProductName,
    decimal Quantity,
    decimal UnitPrice,
    decimal VatRate);
