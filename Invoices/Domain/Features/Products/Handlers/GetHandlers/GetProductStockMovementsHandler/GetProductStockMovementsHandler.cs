using Domain.Features.Products.DtoS;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Domain.Features.Products.Handlers.GetHandlers.GetProductStockMovementsHandler;

public class GetProductStockMovementsHandler : IRequestHandler<GetProductStockMovementsRequest, List<ProductStockMovementDto>>
{
    private readonly AppDbContext _db;

    public GetProductStockMovementsHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProductStockMovementDto>> Handle(GetProductStockMovementsRequest request, CancellationToken cancellationToken)
    {
        return await _db.StockMovements
            .Where(m => m.ProductId == request.ProductId)
            .Include(m => m.InvoiceItem)
                .ThenInclude(item => item!.Invoice)
            .Include(m => m.CreditNoteItem)
                .ThenInclude(item => item!.CreditNote)
            .Include(m => m.OutgoingInvoiceItem)
                .ThenInclude(item => item!.OutgoingInvoice)
            .OrderByDescending(m => m.MovementDate)
            .ThenByDescending(m => m.Id)
            .Select(m => new ProductStockMovementDto(
                m.Id,
                m.MovementDate,
                m.CreatedAt,
                m.Reason.ToString(),
                m.QuantityChange,
                m.BalanceAfter,
                m.Note,
                m.InvoiceItem != null && m.InvoiceItem.Invoice != null ? m.InvoiceItem.Invoice.Number : null,
                m.CreditNoteItem != null && m.CreditNoteItem.CreditNote != null ? m.CreditNoteItem.CreditNote.Number : null,
                m.OutgoingInvoiceItem != null && m.OutgoingInvoiceItem.OutgoingInvoice != null ? m.OutgoingInvoiceItem.OutgoingInvoice.Number : null))
            .ToListAsync(cancellationToken);
    }
}
