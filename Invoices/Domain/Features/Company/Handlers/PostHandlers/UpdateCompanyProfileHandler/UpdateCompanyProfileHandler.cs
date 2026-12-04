using Domain.Features.Company.DtoS;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Domain.Features.Company.Handlers.PostHandlers.UpdateCompanyProfileHandler;

// Upsert: exactly one CompanyProfile row ever exists. Created on first save
// from the Settings page, updated in place on every save after that.
public class UpdateCompanyProfileHandler : IRequestHandler<UpdateCompanyProfileRequest, CompanyProfileDto>
{
    private readonly AppDbContext _db;

    public UpdateCompanyProfileHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<CompanyProfileDto> Handle(UpdateCompanyProfileRequest request, CancellationToken cancellationToken)
    {
        var profile = await _db.CompanyProfiles.FirstOrDefaultAsync(cancellationToken);
        if (profile is null)
        {
            profile = new CompanyProfile();
            _db.CompanyProfiles.Add(profile);
        }

        profile.Name = request.Name;
        profile.Eik = request.Eik;
        profile.VatNumber = request.VatNumber;
        profile.City = request.City;
        profile.Address = request.Address;
        profile.Mol = request.Mol;
        profile.BankName = request.BankName;
        profile.BankBic = request.BankBic;
        profile.BankIban = request.BankIban;
        profile.BankIbanEur = request.BankIbanEur;
        profile.NextInvoiceNumber = request.NextInvoiceNumber;
        profile.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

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
