namespace Domain.Features.CreditNotes.Services;

public interface ICreditNoteParserFactory
{
    ICreditNoteParser GetParser(string creditNoteXml);
}
