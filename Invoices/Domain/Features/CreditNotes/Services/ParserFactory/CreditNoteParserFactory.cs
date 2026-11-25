namespace Domain.Features.CreditNotes.Services;

public class CreditNoteParserFactory : ICreditNoteParserFactory
{
    private readonly IEnumerable<ICreditNoteParser> _parsers;

    public CreditNoteParserFactory(IEnumerable<ICreditNoteParser> parsers)
    {
        _parsers = parsers;
    }

    public ICreditNoteParser GetParser(string creditNoteXml)
    {
        foreach (var parser in _parsers)
        {
            if (parser.CanParse(creditNoteXml))
            {
                return parser;
            }
        }

        throw new NotSupportedException("No registered parser recognizes this credit-note format.");
    }
}
