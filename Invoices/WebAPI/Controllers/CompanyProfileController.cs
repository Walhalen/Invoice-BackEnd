using Domain.Features.Company.DtoS;
using Domain.Features.Company.Handlers.GetHandlers.GetCompanyProfileHandler;
using Domain.Features.Company.Handlers.PostHandlers.UpdateCompanyProfileHandler;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class CompanyProfileController : ControllerBase
{
    private readonly IMediator _mediator;

    public CompanyProfileController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<CompanyProfileDto>> Get()
    {
        var profile = await _mediator.Send(new GetCompanyProfileRequest());
        if (profile is null)
        {
            return NotFound();
        }

        return Ok(profile);
    }

    [HttpPost]
    public async Task<ActionResult<CompanyProfileDto>> Update([FromBody] UpdateCompanyProfileDto dto)
    {
        var profile = await _mediator.Send(new UpdateCompanyProfileRequest(
            dto.Name, dto.Eik, dto.VatNumber, dto.City, dto.Address, dto.Mol,
            dto.BankName, dto.BankBic, dto.BankIban, dto.BankIbanEur, dto.NextInvoiceNumber));

        return Ok(profile);
    }
}
