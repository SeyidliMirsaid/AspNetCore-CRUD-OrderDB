using AspNetCore_CRUD_One_To_One.DatabaseContext;
using AspNetCore_CRUD_One_To_One.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AspNetCore_CRUD_One_To_One.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly RelationDbContext _db;

        public InvoiceController(RelationDbContext db)
        {
            _db = db;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var invoices = await _db.Invoices.Include(i => i.OrderNav).ToListAsync();
            return Ok(invoices);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var invoice = await _db.Invoices.Include(i => i.OrderNav).FirstOrDefaultAsync(s => s.Id == id);

            if (invoice == null)
                return NotFound();

            return Ok(invoice);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Invoice invoice)
        {
            // Order mövcuddurmu?
            var order = await _db.Orders.FindAsync(invoice.OrderId);
            if (order == null)
                return NotFound("Order not found");

            // 2. Order ödənilibmi?
            if (!order.IsPaid)
                return BadRequest("Order ödənilməyib, invoice yaradıla bilməz");

            // 3. Bu order-in artıq invoice-i varmı?
            var existingInvoice = await _db.Invoices
                .FirstOrDefaultAsync(i => i.OrderId == invoice.OrderId);

            if (existingInvoice != null)
                return Conflict("Bu order-in artıq invoice-i var");

            // 4. Default dəyərləri təyin et
            invoice.InvoiceNumber = invoice.InvoiceNumber ?? $"INV-{DateTime.UtcNow.Ticks}";
            invoice.IssuedAt = DateTime.UtcNow;
            invoice.Status = InvoiceStatus.Issued;
            invoice.Amount = order.TotalAmount;

            // 5. Invoice-i əlavə et
            _db.Invoices.Add(invoice);
            await _db.SaveChangesAsync();

            // 6. Yaranan invoice-i qaytar
            return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, invoice);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Invoice invoice)
        {
            // 1. Mövcud invoice-i tap
            var update_invoice = await _db.Invoices.FindAsync(id);

            // 2. Tapılmadısa xəta ver
            if (update_invoice == null)
                return NotFound("Invoice not found");

            // 3. Məlumatları yenilə
            invoice.InvoiceNumber = update_invoice.InvoiceNumber;
            invoice.Status = update_invoice.Status;

            // 4. Dəyişiklikləri yadda saxla
            await _db.SaveChangesAsync();

            // 5. Yenilənmiş invoice-i qaytar
            return Ok(invoice);
        }
    }
}
