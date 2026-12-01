using Domain.Features.OutgoingInvoices.DtoS;
using MediatR;

namespace Domain.Features.OutgoingInvoices.Handlers.GetHandlers.GetOutgoingInvoiceByIdHandler;

public record GetOutgoingInvoiceByIdRequest(int Id) : IRequest<OutgoingInvoiceDto?>;
