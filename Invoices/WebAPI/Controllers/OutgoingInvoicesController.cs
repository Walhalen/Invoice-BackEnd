using Domain.Features.Company.Handlers.GetHandlers.GetCompanyProfileHandler;
using Domain.Features.OutgoingInvoices.DtoS;
using Domain.Features.OutgoingInvoices.Handlers.GetHandlers.GetOutgoingInvoiceByIdHandler;
using Domain.Features.OutgoingInvoices.Handlers.GetHandlers.GetOutgoingInvoicesHandler;
using Domain.Features.OutgoingInvoices.Handlers.PostHandlers.CreateOutgoingInvoiceHandler;
using Domain.Features.OutgoingInvoices.Handlers.PostHandlers.UpdateOutgoingInvoiceHandler;
using Domain.Features.OutgoingInvoices.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class OutgoingInvoicesController : ControllerBase
{
    private readonly IMediator _mediator;

    public OutgoingInvoicesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<OutgoingInvoiceListItemDto>>> GetAll()
    {
        return await _mediator.Send(new GetOutgoingInvoicesRequest());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OutgoingInvoiceDto>> GetById(int id)
    {
        var invoice = await _mediator.Send(new GetOutgoingInvoiceByIdRequest(id));
        if (invoice is null)
        {
            return NotFound();
        }

        return Ok(invoice);
    }

    [HttpGet("{id:int}/pdf")]
    public async Task<IActionResult> GetPdf(int id)
    {
        var invoice = await _mediator.Send(new GetOutgoingInvoiceByIdRequest(id));
        if (invoice is null)
        {
            return NotFound();
        }

        var company = await _mediator.Send(new GetCompanyProfileRequest());
        if (company is null)
        {
            return BadRequest("Моля, попълнете бизнес информацията в Настройки, преди да изтегляте фактури.");
        }

        var pdfBytes = OutgoingInvoicePdfBuilder.Build(invoice, company);
        return File(pdfBytes, "application/pdf", $"Faktura-{invoice.Number}.pdf");
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOutgoingInvoiceDto dto)
    {
        var result = await _mediator.Send(new CreateOutgoingInvoiceRequest(
            dto.CustomerId,
            dto.IssueDate,
            dto.TaxEventDate,
            dto.PlaceOfTransaction,
            dto.PaymentMethod,
            dto.LegalBasis,
            dto.Items));

        if (!result.Found)
        {
            return NotFound();
        }

        if (!result.Success)
        {
            return BadRequest(result.Error);
        }

        return Ok(new { id = result.OutgoingInvoiceId, number = result.Number });
    }

    [HttpPost("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOutgoingInvoiceDto dto)
    {
        var result = await _mediator.Send(new UpdateOutgoingInvoiceRequest(
            id,
            dto.CustomerId,
            dto.IssueDate,
            dto.TaxEventDate,
            dto.PlaceOfTransaction,
            dto.PaymentMethod,
            dto.LegalBasis,
            dto.Items));

        if (!result.Found)
        {
            return NotFound();
        }

        if (!result.Success)
        {
            return BadRequest(result.Error);
        }

        return Ok();
    }
}
