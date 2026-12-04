namespace Domain.Features.OutgoingInvoices.Services;

// Bulgaria's EU-accession currency-board peg to the euro — fixed by law,
// never fluctuates. Used to show the informational EUR figure alongside the
// native BGN amounts during the pre-adoption dual-display period.
public static class CurrencyConversion
{
    public const decimal BgnPerEur = 1.95583m;

    public static decimal BgnToEur(decimal bgn) => Math.Round(bgn / BgnPerEur, 2, MidpointRounding.AwayFromZero);

    public static decimal EurToBgn(decimal eur) => Math.Round(eur * BgnPerEur, 2, MidpointRounding.AwayFromZero);
}
