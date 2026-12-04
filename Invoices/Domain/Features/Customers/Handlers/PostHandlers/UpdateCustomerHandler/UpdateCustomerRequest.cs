using Domain.Features.Customers.DtoS;
using MediatR;

namespace Domain.Features.Customers.Handlers.PostHandlers.UpdateCustomerHandler;

public record UpdateCustomerRequest(
    int Id,
    string Name,
    string Eik,
    string? VatNumber,
    string City,
    string Address,
    string? Mol) : IRequest<CustomerDto?>;
