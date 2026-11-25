using Domain.Features.CreditNotes.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Domain.Features.CreditNotes;

public static class CreditNotesServiceCollectionExtensions
{
    public static IServiceCollection AddCreditNoteParsers(this IServiceCollection services)
    {
        // No ICreditNoteParser implementations registered yet — see ICreditNoteParser.cs.
        services.AddScoped<ICreditNoteParserFactory, CreditNoteParserFactory>();

        return services;
    }
}
