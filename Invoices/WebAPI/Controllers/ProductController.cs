using Domain.Features.Products.DtoS;
using Domain.Features.Products.Handlers.GetHandlers.GetProductByIdHandler;
using Domain.Features.Products.Handlers.GetHandlers.GetProductStockMovementsHandler;
using Domain.Features.Products.Handlers.PostHandlers.CorrectProductQuantityHandler;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Handlers.GetHandlers;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly IMediator _mediator;


    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductListItemDto>>> GetProducts()
    {
        return await _mediator.Send(new GetProductsRequest());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDetailDto>> GetById(int id)
    {
        var product = await _mediator.Send(new GetProductByIdRequest(id));
        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpGet("{id:int}/movements")]
    public async Task<ActionResult<List<ProductStockMovementDto>>> GetMovements(int id)
    {
        var movements = await _mediator.Send(new GetProductStockMovementsRequest(id));
        return Ok(movements);
    }

    [HttpPost("{id:int}/correction")]
    public async Task<IActionResult> CorrectQuantity(int id, [FromBody] CorrectProductQuantityDto dto)
    {
        var result = await _mediator.Send(new CorrectProductQuantityRequest(id, dto.Reason, dto.Quantity, dto.Note));

        if (!result.Found)
        {
            return NotFound();
        }

        if (!result.Success)
        {
            return BadRequest(result.Error);
        }

        return Ok(new { quantityOnHand = result.QuantityOnHand });
    }
}
