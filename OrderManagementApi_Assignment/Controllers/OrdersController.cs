using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagementApi_Assignment.Data;
using OrderManagementApi_Assignment.Models;

namespace OrderManagementApi_Assignment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // CREATE
        [HttpPost]
        public IActionResult CreateOrder(Order order)
        {
            order.UserName = User.Identity.Name;

            _context.Orders.Add(order);
            _context.SaveChanges();

            return Ok(order);
        }

        // GET ALL
        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var username = User.Identity.Name;
            var orders = _context.Orders.Where(o => o.UserName == username).ToList();
            return Ok(orders);
        }

        // GET ONE
        [HttpGet("{id}")]
        public IActionResult GetOrder(int id)
        {
            var username = User.Identity.Name;
            var order = _context.Orders.FirstOrDefault(o => o.Id == id && o.UserName == username);

            if (order == null) return NotFound();

            return Ok(order);
        }

        // UPDATE
        [HttpPut("{id}")]
        public IActionResult UpdateOrder(int id, Order updated)
        {
            var username = User.Identity.Name;
            var order = _context.Orders.FirstOrDefault(o => o.Id == id && o.UserName == username);

            if (order == null) return NotFound();

            order.ItemName = updated.ItemName;
            order.Quantity = updated.Quantity;
            order.UnitPrice = updated.UnitPrice;

            _context.SaveChanges();
            return Ok(order);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            var username = User.Identity.Name;
            var order = _context.Orders.FirstOrDefault(o => o.Id == id && o.UserName == username);

            if (order == null) return NotFound();

            _context.Orders.Remove(order);
            _context.SaveChanges();

            return Ok("Order deleted");
        }
    }
}
