using Domain;
using Domain.Features.CreditNotes.DtoS;
using Domain.Features.CreditNotes.Handlers.GetHandlers.GetCreditNotesByInvoiceId;
using Domain.Features.CreditNotes.Handlers.PostHandlers.CreateCreditNoteHandler;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class CreditNotesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CreditNotesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("byInvoice/{invoiceId:int}")]
    public async Task<ActionResult<List<CreditNoteDto>>> GetByInvoiceId(int invoiceId)
    {
        var creditNotes = await _mediator.Send(new GetCreditNotesByInvoiceIdRequest(invoiceId));
        return Ok(creditNotes);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateCreditNoteRequestDto dto)
    {
        var result = await _mediator.Send(new CreateCreditNoteRequest(
            dto.InvoiceId,
            dto.Number,
            dto.IssueDate,
            dto.Reason,
            dto.Note,
            dto.Items));

        if (!result.Found)
        {
            return NotFound();
        }

        if (!result.Success)
        {
            return BadRequest(result.Error);
        }

        return Ok(new { creditNoteId = result.CreditNoteId });
    }
}

public record CreateCreditNoteRequestDto(
    int InvoiceId,
    string Number,
    DateTime IssueDate,
    CreditNoteReason Reason,
    string? Note,
    List<CreateCreditNoteItemDto> Items);
