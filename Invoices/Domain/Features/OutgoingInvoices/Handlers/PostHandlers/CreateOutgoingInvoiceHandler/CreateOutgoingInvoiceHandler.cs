using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Domain.Features.OutgoingInvoices.Handlers.PostHandlers.CreateOutgoingInvoiceHandler;

public class CreateOutgoingInvoiceHandler : IRequestHandler<CreateOutgoingInvoiceRequest, CreateOutgoingInvoiceResult>
{
    private readonly AppDbContext _db;

    public CreateOutgoingInvoiceHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<CreateOutgoingInvoiceResult> Handle(CreateOutgoingInvoiceRequest request, CancellationToken cancellationToken)
    {
        if (request.Items.Count == 0)
        {
            return new CreateOutgoingInvoiceResult(true, false, "Добавете поне един ред.", null, null);
        }

        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken);
        if (customer is null)
        {
            return new CreateOutgoingInvoiceResult(false, false, null, null, null);
        }

        var profile = await _db.CompanyProfiles.FirstOrDefaultAsync(cancellationToken);
        if (profile is null)
        {
            return new CreateOutgoingInvoiceResult(
                true, false, "Моля, попълнете бизнес информацията в Настройки, преди да издавате фактури.", null, null);
        }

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
            return new CreateOutgoingInvoiceResult(true, false, "Избран е артикул, който вече не съществува в склада.", null, null);
        }

        foreach (var item in request.Items)
        {
            if (item.Quantity <= 0)
            {
                return new CreateOutgoingInvoiceResult(true, false, $"Количеството трябва да е по-голямо от 0 за \"{item.Description}\".", null, null);
            }

            if (item.ProductId.HasValue)
            {
                var product = products[item.ProductId.Value];
                if (product.QuantityOnHand - item.Quantity < 0)
                {
                    return new CreateOutgoingInvoiceResult(
                        true, false, $"Наличността на \"{product.Name}\" не може да стане отрицателна.", null, null);
                }
            }
        }

        var invoice = new OutgoingInvoice
        {
            CustomerId = customer.Id,
            Number = profile.NextInvoiceNumber.ToString().PadLeft(10, '0'),
            IssueDate = request.IssueDate,
            TaxEventDate = request.TaxEventDate,
            PlaceOfTransaction = request.PlaceOfTransaction,
            PaymentMethod = request.PaymentMethod,
            LegalBasis = request.LegalBasis,
            CreatedAt = DateTime.UtcNow,
        };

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

        invoice.NetAmount = totalNet;
        invoice.VatAmount = totalVat;
        invoice.GrossAmount = totalNet + totalVat;

        profile.NextInvoiceNumber += 1;

        _db.OutgoingInvoices.Add(invoice);
        await _db.SaveChangesAsync(cancellationToken);

        return new CreateOutgoingInvoiceResult(true, true, null, invoice.Id, invoice.Number);
    }
}
