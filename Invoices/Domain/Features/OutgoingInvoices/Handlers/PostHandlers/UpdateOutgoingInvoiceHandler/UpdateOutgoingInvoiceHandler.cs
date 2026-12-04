using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Domain.Features.OutgoingInvoices.Handlers.PostHandlers.UpdateOutgoingInvoiceHandler;

// Edits an already-issued outgoing invoice in place: reverses the stock effect
// of its current items, deletes those items and their StockMovements, then
// validates and re-creates items from the new list exactly like creation
// does. The invoice Number is never touched — it's the legal sequential
// identifier and must stay fixed regardless of what the lines say.
public class UpdateOutgoingInvoiceHandler : IRequestHandler<UpdateOutgoingInvoiceRequest, UpdateOutgoingInvoiceResult>
{
    private readonly AppDbContext _db;

    public UpdateOutgoingInvoiceHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<UpdateOutgoingInvoiceResult> Handle(UpdateOutgoingInvoiceRequest request, CancellationToken cancellationToken)
    {
        var invoice = await _db.OutgoingInvoices
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == request.Id, cancellationToken);

        if (invoice is null)
        {
            return new UpdateOutgoingInvoiceResult(false, false, null);
        }

        if (request.Items.Count == 0)
        {
            return new UpdateOutgoingInvoiceResult(true, false, "Добавете поне един ред.");
        }

        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken);
        if (customer is null)
        {
            return new UpdateOutgoingInvoiceResult(true, false, "Избраният клиент не съществува.");
        }

        // Reverse the stock effect of the invoice's current items before
        // validating the new list, so the availability check below sees true
        // current stock (old quantity given back, exactly as if this
        // invoice never existed).
        var oldItemIds = invoice.Items.Select(i => i.Id).ToList();
        var oldMovements = await _db.StockMovements
            .Where(m => m.OutgoingInvoiceItemId != null && oldItemIds.Contains(m.OutgoingInvoiceItemId.Value))
            .Include(m => m.Product)
            .ToListAsync(cancellationToken);

        foreach (var movement in oldMovements)
        {
            if (movement.Product is not null)
            {
                movement.Product.QuantityOnHand -= movement.QuantityChange; // QuantityChange is negative, so this restores it
                movement.Product.UpdatedAt = DateTime.UtcNow;
            }
        }

        _db.StockMovements.RemoveRange(oldMovements);
        _db.OutgoingInvoiceItems.RemoveRange(invoice.Items);
        invoice.Items.Clear();

        var productIds = request.Items
            .Where(item => item.ProductId.HasValue)
            .Select(item => item.ProductId!.Value)
            .Distinct()
            .ToList();

        var products = await _db.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        if (products.Count != productIds.Count)
        {
            return new UpdateOutgoingInvoiceResult(true, false, "Избран е артикул, който вече не съществува в склада.");
        }

        foreach (var item in request.Items)
        {
            if (item.Quantity <= 0)
            {
                return new UpdateOutgoingInvoiceResult(true, false, $"Количеството трябва да е по-голямо от 0 за \"{item.Description}\".");
            }

            if (item.ProductId.HasValue)
            {
                var product = products[item.ProductId.Value];
                if (product.QuantityOnHand - item.Quantity < 0)
                {
                    return new UpdateOutgoingInvoiceResult(
                        true, false, $"Наличността на \"{product.Name}\" не може да стане отрицателна.");
                }
            }
        }

        decimal totalNet = 0m;
        decimal totalVat = 0m;
        var lineNumber = 1;

        foreach (var item in request.Items)
        {
            var netAmount = item.Quantity * item.UnitPrice;
            var vatAmount = netAmount * item.VatRate / 100m;
            totalNet += netAmount;
            totalVat += vatAmount;

            var invoiceItem = new OutgoingInvoiceItem
            {
                LineNumber = lineNumber++,
                ProductId = item.ProductId,
                Description = item.Description,
                Unit = item.Unit,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                VatRate = item.VatRate,
            };
            invoice.Items.Add(invoiceItem);

            if (item.ProductId.HasValue)
            {
                var product = products[item.ProductId.Value];
                product.QuantityOnHand -= item.Quantity;
                product.UpdatedAt = DateTime.UtcNow;

                _db.StockMovements.Add(new StockMovement
                {
                    Product = product,
                    OutgoingInvoiceItem = invoiceItem,
                    QuantityChange = -item.Quantity,
                    Reason = StockMovementReason.Sale,
                    MovementDate = request.IssueDate,
                    CreatedAt = DateTime.UtcNow,
                    BalanceAfter = product.QuantityOnHand,
                });
            }
        }

        invoice.CustomerId = customer.Id;
        invoice.IssueDate = request.IssueDate;
        invoice.TaxEventDate = request.TaxEventDate;
        invoice.PlaceOfTransaction = request.PlaceOfTransaction;
        invoice.PaymentMethod = request.PaymentMethod;
        invoice.LegalBasis = request.LegalBasis;
        invoice.NetAmount = totalNet;
        invoice.VatAmount = totalVat;
        invoice.GrossAmount = totalNet + totalVat;

        await _db.SaveChangesAsync(cancellationToken);

        return new UpdateOutgoingInvoiceResult(true, true, null);
    }
}
