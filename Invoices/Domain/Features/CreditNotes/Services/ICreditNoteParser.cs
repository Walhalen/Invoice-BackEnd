namespace Domain.Features.CreditNotes.Services;

// Mirrors IInvoiceParser. No concrete implementation exists yet — there is no
// sample supplier credit-note export to validate field mappings against, so
// writing one now would be guessing at a format. Add a concrete parser (and
// register it in CreditNotesServiceCollectionExtensions) once a real sample
// file is available.
public interface ICreditNoteParser
{
    string SupplierCode { get; }
    string SupplierName { get; }

    bool CanParse(string creditNoteXml);
    CreditNote Parse(string creditNoteXml);
}
