using Domain;
using Domain.Features.StockMovements.DtoS;
using Domain.Features.StockMovements.Handlers.GetHandlers.GetStockMovements;
using Domain.Features.StockMovements.Handlers.GetHandlers.GetStockMovementTotals;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class StockMovementsController : ControllerBase
{
    private readonly IMediator _mediator;

    public StockMovementsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<StockMovementRowDto>>> GetAll(
        [FromQuery] string? productName,
        [FromQuery] StockMovementReason? reason,
        [FromQuery] DateTime? dateFrom,
        [FromQuery] DateTime? dateTo,
        [FromQuery] int limit = 200)
    {
        var rows = await _mediator.Send(new GetStockMovementsRequest(productName, reason, dateFrom, dateTo, limit));
        return Ok(rows);
    }

    [HttpGet("totals")]
    public async Task<ActionResult<List<StockMovementTotalDto>>> GetTotals(
        [FromQuery] string? productName,
        [FromQuery] StockMovementReason? reason,
        [FromQuery] DateTime? dateFrom,
        [FromQuery] DateTime? dateTo,
        [FromQuery] string groupBy = "reason")
    {
        var totals = await _mediator.Send(new GetStockMovementTotalsRequest(productName, reason, dateFrom, dateTo, groupBy));
        return Ok(totals);
    }
}
