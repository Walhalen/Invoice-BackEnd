using Domain.Features.OutgoingInvoices.DtoS;
using MediatR;

namespace Domain.Features.OutgoingInvoices.Handlers.PostHandlers.UpdateOutgoingInvoiceHandler;

public record UpdateOutgoingInvoiceRequest(
    int Id,
    int CustomerId,
    DateTime IssueDate,
    DateTime TaxEventDate,
    string PlaceOfTransaction,
    string PaymentMethod,
    string? LegalBasis,
    List<CreateOutgoingInvoiceItemDto> Items) : IRequest<UpdateOutgoingInvoiceResult>;

public record UpdateOutgoingInvoiceResult(bool Found, bool Success, string? Error);
