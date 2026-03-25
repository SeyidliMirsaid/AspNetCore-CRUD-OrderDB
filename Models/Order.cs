using System;
using System.Text.Json.Serialization;

namespace AspNetCore_CRUD_One_To_One.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        //
        public bool IsPaid { get; set; } = false;
        public DateTime? PaidDate { get; set; } = null;
        public string PaymentMethod { get; set; } = string.Empty;

        // Navigation property
        [JsonIgnore]
        public Invoice InvoiceNav { get; set; }
    }
    public enum OrderStatus
    {
        Pending,     // Gözləmədə
        Confirmed,   // Ödəndi
        Canceled     // Ləğv olundu
    }
}
