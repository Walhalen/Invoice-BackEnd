using Domain.Features.Company.DtoS;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Domain.Features.Company.Handlers.GetHandlers.GetCompanyProfileHandler;

public class GetCompanyProfileHandler : IRequestHandler<GetCompanyProfileRequest, CompanyProfileDto?>
{
    private readonly AppDbContext _db;

    public GetCompanyProfileHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<CompanyProfileDto?> Handle(GetCompanyProfileRequest request, CancellationToken cancellationToken)
    {
        var profile = await _db.CompanyProfiles.FirstOrDefaultAsync(cancellationToken);
        if (profile is null)
        {
            return null;
        }

        return new CompanyProfileDto(
            profile.Id,
            profile.Name,
            profile.Eik,
            profile.VatNumber,
            profile.City,
            profile.Address,
            profile.Mol,
            profile.BankName,
            profile.BankBic,
            profile.BankIban,
            profile.BankIbanEur,
            profile.NextInvoiceNumber);
    }
}
