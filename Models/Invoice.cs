using System;
using System.Text.Json.Serialization;

namespace AspNetCore_CRUD_One_To_One.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
        public decimal Amount { get; set; } = 0;
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Draft;

        // FK property
        public int OrderId { get; set; }

        // Navigation property
        public Order OrderNav { get; set; } = null!;
    }

    public enum InvoiceStatus
    {
        Draft,    // Taslak
        Issued,   // Kəsildi
        Canceled  // Ləğv olundu
    }
}
