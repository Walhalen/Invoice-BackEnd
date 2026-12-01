using Domain.Features.Products.Entity;
using Microsoft.EntityFrameworkCore;

namespace Domain;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Product> Products  => Set<Product>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<CreditNote> CreditNotes => Set<CreditNote>();
    public DbSet<CreditNoteItem> CreditNoteItems => Set<CreditNoteItem>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CompanyProfile> CompanyProfiles => Set<CompanyProfile>();
    public DbSet<OutgoingInvoice> OutgoingInvoices => Set<OutgoingInvoice>();
    public DbSet<OutgoingInvoiceItem> OutgoingInvoiceItems => Set<OutgoingInvoiceItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Invoices already cascade from Suppliers, so cascading CreditNotes from
        // Suppliers too would give SQL Server two cascade paths to the same table
        // (direct, and via Invoice) and it refuses to create the FK. Restrict
        // instead — deleting a Supplier must go through its Invoices anyway.
        modelBuilder.Entity<CreditNote>()
            .HasOne(cn => cn.Supplier)
            .WithMany()
            .HasForeignKey(cn => cn.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        // Same multiple-cascade-paths problem one level down: CreditNoteItems is
        // reachable both from InvoiceItem and from CreditNote->Invoice.
        modelBuilder.Entity<CreditNoteItem>()
            .HasOne(ci => ci.InvoiceItem)
            .WithMany()
            .HasForeignKey(ci => ci.InvoiceItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
