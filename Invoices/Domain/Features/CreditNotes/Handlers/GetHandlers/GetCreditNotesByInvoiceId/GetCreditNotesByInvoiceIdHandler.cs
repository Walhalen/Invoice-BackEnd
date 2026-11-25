using Domain.Features.CreditNotes.DtoS;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Domain.Features.CreditNotes.Handlers.GetHandlers.GetCreditNotesByInvoiceId;

public class GetCreditNotesByInvoiceIdHandler : IRequestHandler<GetCreditNotesByInvoiceIdRequest, List<CreditNoteDto>>
{
    private readonly AppDbContext _db;

    public GetCreditNotesByInvoiceIdHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<CreditNoteDto>> Handle(GetCreditNotesByInvoiceIdRequest request, CancellationToken cancellationToken)
    {
        return await _db.CreditNotes
            .Where(creditNote => creditNote.InvoiceId == request.InvoiceId)
            .OrderByDescending(creditNote => creditNote.IssueDate)
            .Select(creditNote => new CreditNoteDto(
                creditNote.Id,
                creditNote.InvoiceId,
                creditNote.Number,
                creditNote.IssueDate,
                creditNote.Reason,
                creditNote.Note,
                creditNote.NetAmount,
                creditNote.VatAmount,
                creditNote.GrossAmount,
                creditNote.Items.Select(item => new CreditNoteItemDto(
                    item.Id,
                    item.InvoiceItemId,
                    item.InvoiceItem!.Name,
                    item.Quantity,
                    item.UnitPrice,
                    item.VatRate)).ToList()))
            .ToListAsync(cancellationToken);
    }
}
