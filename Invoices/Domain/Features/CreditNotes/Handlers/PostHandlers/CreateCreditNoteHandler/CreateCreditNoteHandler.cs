using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Domain.Features.CreditNotes.Handlers.PostHandlers.CreateCreditNoteHandler;

public class CreateCreditNoteHandler : IRequestHandler<CreateCreditNoteRequest, CreateCreditNoteResult>
{
    private readonly AppDbContext _db;

    public CreateCreditNoteHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<CreateCreditNoteResult> Handle(CreateCreditNoteRequest request, CancellationToken cancellationToken)
    {
        if (request.Items.Count == 0)
        {
            return new CreateCreditNoteResult(true, false, "Изберете поне един артикул за връщане.", null);
        }

        var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.Id == request.InvoiceId, cancellationToken);
        if (invoice is null)
        {
            return new CreateCreditNoteResult(false, false, null, null);
        }

        // Collapse duplicate lines for the same InvoiceItemId before validating, so a
        // client sending the same line twice can't bypass the remaining-quantity check.
        var requestedByItem = request.Items
            .GroupBy(item => item.InvoiceItemId)
            .ToDictionary(group => group.Key, group => group.Sum(item => item.Quantity));

        var itemIds = requestedByItem.Keys.ToList();
        var invoiceItems = await _db.InvoiceItems
            .Include(item => item.Product)
            .Where(item => itemIds.Contains(item.Id))
            .ToListAsync(cancellationToken);

        if (invoiceItems.Count != itemIds.Count || invoiceItems.Any(item => item.InvoiceId != request.InvoiceId))
        {
            return new CreateCreditNoteResult(true, false, "Избраните артикули не принадлежат на тази фактура.", null);
        }

        var alreadyReturnedByItem = await _db.CreditNoteItems
            .Where(creditNoteItem => itemIds.Contains(creditNoteItem.InvoiceItemId))
            .GroupBy(creditNoteItem => creditNoteItem.InvoiceItemId)
            .Select(group => new { InvoiceItemId = group.Key, Quantity = group.Sum(creditNoteItem => creditNoteItem.Quantity) })
            .ToDictionaryAsync(x => x.InvoiceItemId, x => x.Quantity, cancellationToken);

        var creditNote = new CreditNote
        {
            SupplierId = invoice.SupplierId,
            InvoiceId = invoice.Id,
            Number = request.Number,
            IssueDate = request.IssueDate,
            Reason = request.Reason,
            Note = request.Note,
            CreatedAt = DateTime.UtcNow,
        };

        decimal totalNet = 0m;
        decimal totalVat = 0m;

        foreach (var (invoiceItemId, requestedQuantity) in requestedByItem)
        {
            if (requestedQuantity <= 0)
            {
                return new CreateCreditNoteResult(true, false, "Количеството трябва да е по-голямо от 0.", null);
            }

            var invoiceItem = invoiceItems.First(item => item.Id == invoiceItemId);
            var alreadyReturned = alreadyReturnedByItem.GetValueOrDefault(invoiceItemId, 0m);
            var remaining = invoiceItem.Quantity - alreadyReturned;

            if (requestedQuantity > remaining)
            {
                return new CreateCreditNoteResult(
                    true,
                    false,
                    $"Опитвате се да върнете повече от наличното за \"{invoiceItem.Name}\" (остават {remaining}).",
                    null);
            }

            var product = invoiceItem.Product;
            if (product is not null && product.QuantityOnHand - requestedQuantity < 0)
            {
                return new CreateCreditNoteResult(
                    true,
                    false,
                    $"Наличността на \"{product.Name}\" не може да стане отрицателна.",
                    null);
            }

            var netAmount = requestedQuantity * invoiceItem.UnitPrice;
            var vatAmount = netAmount * invoiceItem.VatRate / 100m;
            totalNet += netAmount;
            totalVat += vatAmount;

            var creditNoteItem = new CreditNoteItem
            {
                InvoiceItemId = invoiceItem.Id,
                Quantity = requestedQuantity,
                UnitPrice = invoiceItem.UnitPrice,
                VatRate = invoiceItem.VatRate,
            };
            creditNote.Items.Add(creditNoteItem);

            if (product is not null)
            {
                product.QuantityOnHand -= requestedQuantity;
                product.UpdatedAt = DateTime.UtcNow;

                _db.StockMovements.Add(new StockMovement
                {
                    Product = product,
                    CreditNoteItem = creditNoteItem,
                    QuantityChange = -requestedQuantity,
                    Reason = StockMovementReason.Return,
                    MovementDate = request.IssueDate,
                    CreatedAt = DateTime.UtcNow,
                    BalanceAfter = product.QuantityOnHand,
                    Note = request.Note,
                });
            }
        }

        creditNote.NetAmount = totalNet;
        creditNote.VatAmount = totalVat;
        creditNote.GrossAmount = totalNet + totalVat;

        _db.CreditNotes.Add(creditNote);
        await _db.SaveChangesAsync(cancellationToken);

        return new CreateCreditNoteResult(true, true, null, creditNote.Id);
    }
}
