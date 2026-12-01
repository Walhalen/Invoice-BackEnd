namespace Domain.Features.Customers.DtoS;

public record CreateCustomerDto(
    string Name,
    string Eik,
    string? VatNumber,
    string City,
    string Address,
    string? Mol);
