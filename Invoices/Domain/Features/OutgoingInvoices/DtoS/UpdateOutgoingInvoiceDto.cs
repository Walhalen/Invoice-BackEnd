namespace Domain.Features.OutgoingInvoices.DtoS;

public record UpdateOutgoingInvoiceDto(
    int CustomerId,
    DateTime IssueDate,
    DateTime TaxEventDate,
    string PlaceOfTransaction,
    string PaymentMethod,
    string? LegalBasis,
    List<CreateOutgoingInvoiceItemDto> Items);
