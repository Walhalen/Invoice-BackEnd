using Domain.Features.Customers.DtoS;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Domain.Features.Customers.Handlers.PostHandlers.UpdateCustomerHandler;

public class UpdateCustomerHandler : IRequestHandler<UpdateCustomerRequest, CustomerDto?>
{
    private readonly AppDbContext _db;

    public UpdateCustomerHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<CustomerDto?> Handle(UpdateCustomerRequest request, CancellationToken cancellationToken)
    {
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
        if (customer is null)
        {
            return null;
        }

        customer.Name = request.Name;
        customer.Eik = request.Eik;
        customer.VatNumber = request.VatNumber;
        customer.City = request.City;
        customer.Address = request.Address;
        customer.Mol = request.Mol;

        await _db.SaveChangesAsync(cancellationToken);

        return new CustomerDto(
            customer.Id,
            customer.Name,
            customer.Eik,
            customer.VatNumber,
            customer.City,
            customer.Address,
            customer.Mol);
    }
}
