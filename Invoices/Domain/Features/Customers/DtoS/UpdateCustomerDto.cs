namespace Domain.Features.Customers.DtoS;

public record UpdateCustomerDto(
    string Name,
    string Eik,
    string? VatNumber,
    string City,
    string Address,
    string? Mol);
