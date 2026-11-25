using Domain.Features.CreditNotes.DtoS;
using MediatR;

namespace Domain.Features.CreditNotes.Handlers.GetHandlers.GetCreditNotesByInvoiceId;

public record GetCreditNotesByInvoiceIdRequest(int InvoiceId) : IRequest<List<CreditNoteDto>>;
