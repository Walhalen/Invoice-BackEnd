namespace Domain.Features.OutgoingInvoices.DtoS;

public record OutgoingInvoiceListItemDto(
    int Id,
    string Number,
    string CustomerName,
    DateTime IssueDate,
    decimal NetAmount,
    decimal VatAmount,
    decimal GrossAmount);
