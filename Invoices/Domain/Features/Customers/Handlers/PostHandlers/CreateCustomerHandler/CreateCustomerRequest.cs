using Domain.Features.Customers.DtoS;
using MediatR;

namespace Domain.Features.Customers.Handlers.PostHandlers.CreateCustomerHandler;

public record CreateCustomerRequest(
    string Name,
    string Eik,
    string? VatNumber,
    string City,
    string Address,
    string? Mol) : IRequest<CustomerDto>;
