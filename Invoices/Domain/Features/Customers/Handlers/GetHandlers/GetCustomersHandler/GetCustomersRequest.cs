using Domain.Features.Customers.DtoS;
using MediatR;

namespace Domain.Features.Customers.Handlers.GetHandlers.GetCustomersHandler;

public record GetCustomersRequest : IRequest<List<CustomerDto>>;
