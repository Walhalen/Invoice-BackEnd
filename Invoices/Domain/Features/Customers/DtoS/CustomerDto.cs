namespace Domain.Features.Customers.DtoS;

public record CustomerDto(
    int Id,
    string Name,
    string Eik,
    string? VatNumber,
    string City,
    string Address,
    string? Mol);
