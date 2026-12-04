namespace Domain.Features.Company.DtoS;

public record UpdateCompanyProfileDto(
    string Name,
    string Eik,
    string? VatNumber,
    string City,
    string Address,
    string? Mol,
    string? BankName,
    string? BankBic,
    string? BankIban,
    string? BankIbanEur,
    int NextInvoiceNumber);
