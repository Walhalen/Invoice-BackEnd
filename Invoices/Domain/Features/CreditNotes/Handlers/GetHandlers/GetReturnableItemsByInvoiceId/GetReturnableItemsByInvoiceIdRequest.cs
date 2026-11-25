using Domain.Features.CreditNotes.DtoS;
using MediatR;

namespace Domain.Features.CreditNotes.Handlers.GetHandlers.GetReturnableItemsByInvoiceId;

public record GetReturnableItemsByInvoiceIdRequest(int InvoiceId) : IRequest<List<ReturnableInvoiceLineDto>>;
