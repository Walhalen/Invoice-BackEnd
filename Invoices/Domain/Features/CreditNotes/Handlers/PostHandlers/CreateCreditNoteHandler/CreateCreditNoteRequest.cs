using Domain.Features.CreditNotes.DtoS;
using MediatR;

namespace Domain.Features.CreditNotes.Handlers.PostHandlers.CreateCreditNoteHandler;

public record CreateCreditNoteRequest(
    int InvoiceId,
    string Number,
    DateTime IssueDate,
    CreditNoteReason Reason,
    string? Note,
    List<CreateCreditNoteItemDto> Items) : IRequest<CreateCreditNoteResult>;

public record CreateCreditNoteResult(bool Found, bool Success, string? Error, int? CreditNoteId);
