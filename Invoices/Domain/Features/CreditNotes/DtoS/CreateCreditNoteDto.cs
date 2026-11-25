namespace Domain.Features.CreditNotes.DtoS;

public record CreateCreditNoteItemDto(int InvoiceItemId, decimal Quantity);

public record CreateCreditNoteDto(
    string Number,
    DateTime IssueDate,
    CreditNoteReason Reason,
    string? Note,
    List<CreateCreditNoteItemDto> Items);
