using Domain.Features.CreditNotes.DtoS;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Domain.Features.CreditNotes.Handlers.GetHandlers.GetReturnableItemsByInvoiceId;

public class GetReturnableItemsByInvoiceIdHandler : IRequestHandler<GetReturnableItemsByInvoiceIdRequest, List<ReturnableInvoiceLineDto>>
{
    private readonly AppDbContext _db;

    public GetReturnableItemsByInvoiceIdHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ReturnableInvoiceLineDto>> Handle(GetReturnableItemsByInvoiceIdRequest request, CancellationToken cancellationToken)
    {
        var lines = await _db.InvoiceItems
            .Where(item => item.InvoiceId == request.InvoiceId)
            .Select(item => new
            {
                item.Id,
                item.ProductId,
                item.Name,
                item.Quantity,
                item.UnitPrice,
                item.VatRate,
                AlreadyReturned = _db.CreditNoteItems
                    .Where(creditNoteItem => creditNoteItem.InvoiceItemId == item.Id)
                    .Sum(creditNoteItem => (decimal?)creditNoteItem.Quantity) ?? 0m,
            })
            .ToListAsync(cancellationToken);

        return lines
            .Select(line => new ReturnableInvoiceLineDto(
                line.Id,
                line.ProductId,
                line.Name,
                line.Quantity,
                line.AlreadyReturned,
                line.Quantity - line.AlreadyReturned,
                line.UnitPrice,
                line.VatRate))
            .ToList();
    }
}
