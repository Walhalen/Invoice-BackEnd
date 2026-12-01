using Domain.Features.Customers.DtoS;
using Domain.Features.OutgoingInvoices.DtoS;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Domain.Features.OutgoingInvoices.Handlers.GetHandlers.GetOutgoingInvoiceByIdHandler;

public class GetOutgoingInvoiceByIdHandler : IRequestHandler<GetOutgoingInvoiceByIdRequest, OutgoingInvoiceDto?>
{
    private readonly AppDbContext _db;

    public GetOutgoingInvoiceByIdHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<OutgoingInvoiceDto?> Handle(GetOutgoingInvoiceByIdRequest request, CancellationToken cancellationToken)
    {
        var invoice = await _db.OutgoingInvoices
            .Include(i => i.Customer)
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == request.Id, cancellationToken);

        if (invoice is null || invoice.Customer is null)
        {
            return null;
        }

        return new OutgoingInvoiceDto(
            invoice.Id,
            new CustomerDto(
                invoice.Customer.Id,
                invoice.Customer.Name,
                invoice.Customer.Eik,
                invoice.Customer.VatNumber,
                invoice.Customer.City,
                invoice.Customer.Address,
                invoice.Customer.Mol),
            invoice.Number,
            invoice.IssueDate,
            invoice.TaxEventDate,
            invoice.PlaceOfTransaction,
            invoice.PaymentMethod,
            invoice.LegalBasis,
            invoice.NetAmount,
            invoice.VatAmount,
            invoice.GrossAmount,
            invoice.Items
                .OrderBy(item => item.LineNumber)
                .Select(item => new OutgoingInvoiceItemDto(
                    item.Id,
                    item.ProductId,
                    item.Description,
                    item.Unit,
                    item.Quantity,
                    item.UnitPrice,
                    item.VatRate))
                .ToList());
    }
}
