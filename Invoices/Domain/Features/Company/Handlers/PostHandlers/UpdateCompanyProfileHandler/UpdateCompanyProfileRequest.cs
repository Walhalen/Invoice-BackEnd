using Domain.Features.Company.DtoS;
using MediatR;

namespace Domain.Features.Company.Handlers.PostHandlers.UpdateCompanyProfileHandler;

public record UpdateCompanyProfileRequest(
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
    int NextInvoiceNumber) : IRequest<CompanyProfileDto>;
