namespace Domain.Features.OutgoingInvoices.DtoS;

public record CreateOutgoingInvoiceItemDto(
    int? ProductId,
    string Description,
    string Unit,
    decimal Quantity,
    decimal UnitPrice,
    decimal VatRate);

public record CreateOutgoingInvoiceDto(
    int CustomerId,
    DateTime IssueDate,
    DateTime TaxEventDate,
    string PlaceOfTransaction,
    string PaymentMethod,
    string? LegalBasis,
    List<CreateOutgoingInvoiceItemDto> Items);
