namespace Domain.Features.CreditNotes.DtoS;

public record CreditNoteDto(
    int Id,
    int InvoiceId,
    string Number,
    DateTime IssueDate,
    CreditNoteReason Reason,
    string? Note,
    decimal NetAmount,
    decimal VatAmount,
    decimal GrossAmount,
    List<CreditNoteItemDto> Items);
