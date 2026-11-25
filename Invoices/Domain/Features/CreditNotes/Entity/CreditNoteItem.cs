using System.ComponentModel.DataAnnotations.Schema;

namespace Domain;

// One line of a CreditNote, always tied to the specific original InvoiceItem it
// reduces. Quantity/UnitPrice/VatRate are copied from that InvoiceItem at creation
// time — the original line is never edited, so this is the only place a partial
// or repeated return is actually recorded.
public class CreditNoteItem
{
    public int Id { get; set; }

    public int CreditNoteId { get; set; }
    public CreditNote? CreditNote { get; set; }

    public int InvoiceItemId { get; set; }
    public InvoiceItem? InvoiceItem { get; set; }

    [Column(TypeName = "decimal(5,0)")]
    public decimal Quantity { get; set; }

    [Column(TypeName = "decimal(9,2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(2,0)")]
    public decimal VatRate { get; set; }
}
