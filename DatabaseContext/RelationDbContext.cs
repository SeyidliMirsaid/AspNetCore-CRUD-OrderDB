using AspNetCore_CRUD_One_To_One.Models;
using Microsoft.EntityFrameworkCore;

namespace AspNetCore_CRUD_One_To_One.DatabaseContext
{
    public class RelationDbContext : DbContext
    {
        public RelationDbContext(DbContextOptions context) : base(context)
        {}

        public DbSet<Order> Orders { get; set; }
        public DbSet<Invoice> Invoices { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Order - Invoice əlaqəsi (1-to-1)
            modelBuilder.Entity<Order>()
                .HasOne(o => o.InvoiceNav)
                .WithOne(i => i.OrderNav)
                .HasForeignKey<Invoice>(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // OrderNumber unikal olsun
            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            // InvoiceNumber unikal olsun
            modelBuilder.Entity<Invoice>()
                .HasIndex(i => i.InvoiceNumber)
                .IsUnique();
        }
    }
}
