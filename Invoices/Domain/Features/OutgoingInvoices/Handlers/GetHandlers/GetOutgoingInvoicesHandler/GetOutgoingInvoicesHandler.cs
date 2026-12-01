using Domain.Features.OutgoingInvoices.DtoS;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Domain.Features.OutgoingInvoices.Handlers.GetHandlers.GetOutgoingInvoicesHandler;

public class GetOutgoingInvoicesHandler : IRequestHandler<GetOutgoingInvoicesRequest, List<OutgoingInvoiceListItemDto>>
{
    private readonly AppDbContext _db;

    public GetOutgoingInvoicesHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<OutgoingInvoiceListItemDto>> Handle(GetOutgoingInvoicesRequest request, CancellationToken cancellationToken)
    {
        return await _db.OutgoingInvoices
            .Include(invoice => invoice.Customer)
            .OrderByDescending(invoice => invoice.IssueDate)
            .Select(invoice => new OutgoingInvoiceListItemDto(
                invoice.Id,
                invoice.Number,
                invoice.Customer != null ? invoice.Customer.Name : string.Empty,
                invoice.IssueDate,
                invoice.NetAmount,
                invoice.VatAmount,
                invoice.GrossAmount))
            .ToListAsync(cancellationToken);
    }
}
