using AspNetCore_CRUD_One_To_One.DatabaseContext;
using AspNetCore_CRUD_One_To_One.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace AspNetCore_CRUD_One_To_One.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly RelationDbContext _db;
        public OrderController(RelationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Orders.Include(o => o.InvoiceNav).ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var list = await _db.Orders.Include(o => o.InvoiceNav).FirstOrDefaultAsync(o => o.Id == id);
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Order order)
        {
            var exist = await _db.Orders.Include(t=>t.InvoiceNav).AnyAsync(t => t.OrderNumber == order.OrderNumber);
            if (exist)
                return BadRequest("This order number already exists");

            // Default dəyərlər
            order.CreatedAt = DateTime.UtcNow;
            order.Status = OrderStatus.Pending;
            order.IsPaid = false;
            order.PaidDate = null;
            order.PaymentMethod = string.Empty;

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Order update_order)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order == null) return NotFound();

            // Yalnız dəyişə bilən məlumatlar
            order.TotalAmount = update_order.TotalAmount;

            await _db.SaveChangesAsync();
            return Ok(order);

            //_db.Entry(order).CurrentValues.SetValues(order); // yalniz yazilmis propertileri update eder, digerlerini ignore eder
            // _db.Entry(selectedOrder).State = EntityState.Modified; 
            // burda ise butun propertileri update eder, eger yazilmamis prepertiler varsa onlar null olur
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order is null)
                return NotFound("There is no such a order");

            _db.Orders.Remove(order);
            await _db.SaveChangesAsync();

            return Ok("Order has been deleted");
        }
    }
}