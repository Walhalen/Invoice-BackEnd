using Domain.Features.Company.DtoS;
using MediatR;

namespace Domain.Features.Company.Handlers.GetHandlers.GetCompanyProfileHandler;

public record GetCompanyProfileRequest : IRequest<CompanyProfileDto?>;
