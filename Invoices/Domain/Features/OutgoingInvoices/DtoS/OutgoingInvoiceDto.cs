using Domain.Features.Customers.DtoS;

namespace Domain.Features.OutgoingInvoices.DtoS;

public record OutgoingInvoiceDto(
    int Id,
    CustomerDto Customer,
    string Number,
    DateTime IssueDate,
    DateTime TaxEventDate,
    string PlaceOfTransaction,
    string PaymentMethod,
    string? LegalBasis,
    decimal NetAmount,
    decimal VatAmount,
    decimal GrossAmount,
    List<OutgoingInvoiceItemDto> Items);
