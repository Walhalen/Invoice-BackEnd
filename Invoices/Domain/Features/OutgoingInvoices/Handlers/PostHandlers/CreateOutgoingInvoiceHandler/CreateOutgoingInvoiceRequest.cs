using Domain.Features.OutgoingInvoices.DtoS;
using MediatR;

namespace Domain.Features.OutgoingInvoices.Handlers.PostHandlers.CreateOutgoingInvoiceHandler;

public record CreateOutgoingInvoiceRequest(
    int CustomerId,
    DateTime IssueDate,
    DateTime TaxEventDate,
    string PlaceOfTransaction,
    string PaymentMethod,
    string? LegalBasis,
    List<CreateOutgoingInvoiceItemDto> Items) : IRequest<CreateOutgoingInvoiceResult>;

public record CreateOutgoingInvoiceResult(bool Found, bool Success, string? Error, int? OutgoingInvoiceId, string? Number);
