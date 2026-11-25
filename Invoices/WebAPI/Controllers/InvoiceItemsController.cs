using Domain.Features.CreditNotes.DtoS;
using Domain.Features.CreditNotes.Handlers.GetHandlers.GetReturnableItemsByInvoiceId;
using Domain.Features.IncomingInvoices.Dtos;
using Domain.Features.InvoiceItems.Handlers.GetHandlers.GetInvoiceItemsByInvoiceId;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class InvoiceItemsController : ControllerBase
{
    private readonly IMediator _mediator;

    public InvoiceItemsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("byInvoice/{invoiceId:int}")]
    public async Task<ActionResult<ICollection<InvoiceItemDto>>> GetByInvoiceId(int invoiceId)
    {
        var items = await _mediator.Send(new GetInvoiceItemsByInvoiceIdRequest(invoiceId));
        return Ok(items);
    }

    [HttpGet("returnable/{invoiceId:int}")]
    public async Task<ActionResult<List<ReturnableInvoiceLineDto>>> GetReturnableByInvoiceId(int invoiceId)
    {
        var items = await _mediator.Send(new GetReturnableItemsByInvoiceIdRequest(invoiceId));
        return Ok(items);
    }
}
