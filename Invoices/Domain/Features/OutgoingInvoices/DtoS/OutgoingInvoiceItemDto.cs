namespace Domain.Features.OutgoingInvoices.DtoS;

public record OutgoingInvoiceItemDto(
    int Id,
    int? ProductId,
    string Description,
    string Unit,
    decimal Quantity,
    decimal UnitPrice,
    decimal VatRate);
