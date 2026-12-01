using Domain.Features.Customers.DtoS;
using MediatR;

namespace Domain.Features.Customers.Handlers.PostHandlers.CreateCustomerHandler;

public class CreateCustomerHandler : IRequestHandler<CreateCustomerRequest, CustomerDto>
{
    private readonly AppDbContext _db;

    public CreateCustomerHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<CustomerDto> Handle(CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        var customer = new Customer
        {
            Name = request.Name,
            Eik = request.Eik,
            VatNumber = request.VatNumber,
            City = request.City,
            Address = request.Address,
            Mol = request.Mol,
            CreatedAt = DateTime.UtcNow,
        };

        _db.Customers.Add(customer);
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
