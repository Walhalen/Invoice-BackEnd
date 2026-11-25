using System.ComponentModel.DataAnnotations.Schema;

namespace Domain;

// Only one reason exists today ("returned goods"), but this is modeled as an
// enum (not a string) so new reasons can be added later without a data migration.
public enum CreditNoteReason
{
    ReturnedGoods = 1,
}

// A credit note (кредитно известие) reduces a previously-issued Invoice without
// ever editing or deleting it — both documents stay in the database permanently,
// per чл. 115 ЗДДС. Number/IssueDate are the SUPPLIER's own document identity
// (typed in by hand, same idea as Invoice.Number), not locally generated.
public class CreditNote
{
    public int Id { get; set; }

    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public int InvoiceId { get; set; }
    public Invoice? Invoice { get; set; }

    public string Number { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public CreditNoteReason Reason { get; set; }
    public string? Note { get; set; }

    [Column(TypeName = "decimal(11,2)")]
    public decimal NetAmount { get; set; }

    [Column(TypeName = "decimal(11,2)")]
    public decimal VatAmount { get; set; }

    [Column(TypeName = "decimal(11,2)")]
    public decimal GrossAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<CreditNoteItem> Items { get; set; } = new List<CreditNoteItem>();
}
