using Domain.Features.Customers.DtoS;
using Domain.Features.Customers.Handlers.GetHandlers.GetCustomersHandler;
using Domain.Features.Customers.Handlers.PostHandlers.CreateCustomerHandler;
using Domain.Features.Customers.Handlers.PostHandlers.UpdateCustomerHandler;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<CustomerDto>>> GetCustomers()
    {
        return await _mediator.Send(new GetCustomersRequest());
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> CreateCustomer([FromBody] CreateCustomerDto dto)
    {
        var customer = await _mediator.Send(new CreateCustomerRequest(
            dto.Name, dto.Eik, dto.VatNumber, dto.City, dto.Address, dto.Mol));

        return Ok(customer);
    }

    [HttpPost("{id:int}")]
    public async Task<ActionResult<CustomerDto>> UpdateCustomer(int id, [FromBody] UpdateCustomerDto dto)
    {
        var customer = await _mediator.Send(new UpdateCustomerRequest(
            id, dto.Name, dto.Eik, dto.VatNumber, dto.City, dto.Address, dto.Mol));

        if (customer is null)
        {
            return NotFound();
        }

        return Ok(customer);
    }
}
