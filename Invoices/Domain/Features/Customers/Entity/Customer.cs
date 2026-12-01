namespace Domain;

// The "Получател" (recipient) on an outgoing invoice — a client we sell to,
// as opposed to Supplier (who we buy from).
public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Eik { get; set; } = string.Empty;
    public string? VatNumber { get; set; }
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Mol { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<OutgoingInvoice> OutgoingInvoices { get; set; } = new List<OutgoingInvoice>();
}
