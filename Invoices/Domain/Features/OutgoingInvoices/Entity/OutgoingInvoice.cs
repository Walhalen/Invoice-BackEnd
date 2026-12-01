using System.ComponentModel.DataAnnotations.Schema;

namespace Domain;

// A "Фактура" we issue to a Customer — the mirror of the incoming Invoice,
// but we are the "Доставчик" (issuer) here instead of the recipient. Amounts
// are stored in BGN (the app's native currency); EUR is a derived display
// value computed at the fixed accession peg, never stored.
public class OutgoingInvoice
{
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    // Gapless sequential number assigned at creation from
    // CompanyProfile.NextInvoiceNumber — zero-padded to 10 digits for display,
    // stored as plain text since it's a legal document identifier, not a value
    // to do arithmetic on.
    public string Number { get; set; } = string.Empty;

    public DateTime IssueDate { get; set; }
    public DateTime TaxEventDate { get; set; }
    public string PlaceOfTransaction { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public string? LegalBasis { get; set; }

    [Column(TypeName = "decimal(11,2)")]
    public decimal NetAmount { get; set; }

    [Column(TypeName = "decimal(11,2)")]
    public decimal VatAmount { get; set; }

    [Column(TypeName = "decimal(11,2)")]
    public decimal GrossAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<OutgoingInvoiceItem> Items { get; set; } = new List<OutgoingInvoiceItem>();
}
