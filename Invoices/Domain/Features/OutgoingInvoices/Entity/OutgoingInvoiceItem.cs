using System.ComponentModel.DataAnnotations.Schema;
using Domain.Features.Products.Entity;

namespace Domain;

// One line of an OutgoingInvoice. ProductId is nullable: a line sold from
// stock (the "Избор от склад" tab) is linked to a Product and decrements its
// QuantityOnHand; a manual/service line (the "Ръчно въвеждане" tab) is typed
// in free-hand via Description and has no stock to move.
public class OutgoingInvoiceItem
{
    public int Id { get; set; }

    public int OutgoingInvoiceId { get; set; }
    public OutgoingInvoice? OutgoingInvoice { get; set; }

    public int? ProductId { get; set; }
    public Product? Product { get; set; }

    public int LineNumber { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Unit { get; set; } = "бр.";

    // Unlike InvoiceItem (always whole supplier-part counts), a line here can
    // be labor/service sold in fractional units (e.g. 1.5 hours) — needs
    // decimal places, not the whole-number precision used elsewhere.
    [Column(TypeName = "decimal(9,2)")]
    public decimal Quantity { get; set; }

    [Column(TypeName = "decimal(9,2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(2,0)")]
    public decimal VatRate { get; set; }
}
