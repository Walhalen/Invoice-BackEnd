using Domain.Features.Customers.DtoS;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Domain.Features.Customers.Handlers.GetHandlers.GetCustomersHandler;

public class GetCustomersHandler : IRequestHandler<GetCustomersRequest, List<CustomerDto>>
{
    private readonly AppDbContext _db;

    public GetCustomersHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<CustomerDto>> Handle(GetCustomersRequest request, CancellationToken cancellationToken)
    {
        return await _db.Customers
            .OrderBy(customer => customer.Name)
            .Select(customer => new CustomerDto(
                customer.Id,
                customer.Name,
                customer.Eik,
                customer.VatNumber,
                customer.City,
                customer.Address,
                customer.Mol))
            .ToListAsync(cancellationToken);
    }
}
