namespace Domain;

// The "Доставчик" (issuer) block on every outgoing invoice — our own business
// data. Exactly one row ever exists; edited from the Settings page, never
// created/deleted through normal use.
public class CompanyProfile
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Eik { get; set; } = string.Empty;
    public string? VatNumber { get; set; }
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Mol { get; set; }
    public string? BankName { get; set; }
    public string? BankBic { get; set; }
    public string? BankIban { get; set; }

    // Optional separate EUR-denominated account. Outgoing invoices are issued
    // in EUR now, so this is shown as the primary payment account on them
    // when set — BankIban above stays whatever currency it always was
    // (typically BGN), shown only as a secondary reference.
    public string? BankIbanEur { get; set; }

    // The number to assign to the NEXT outgoing invoice created. Incremented
    // by CreateOutgoingInvoiceHandler after each successful issue — Bulgarian
    // law requires a gapless sequential series, so this must never be reused
    // or skipped, and editing it here is only meant for seeding where an
    // existing paper/other-system series left off.
    public int NextInvoiceNumber { get; set; } = 1000000000;

    public DateTime UpdatedAt { get; set; }
}
