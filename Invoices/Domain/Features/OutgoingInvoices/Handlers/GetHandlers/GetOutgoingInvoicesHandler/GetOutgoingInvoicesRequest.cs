using Domain.Features.OutgoingInvoices.DtoS;
using MediatR;

namespace Domain.Features.OutgoingInvoices.Handlers.GetHandlers.GetOutgoingInvoicesHandler;

public record GetOutgoingInvoicesRequest : IRequest<List<OutgoingInvoiceListItemDto>>;
